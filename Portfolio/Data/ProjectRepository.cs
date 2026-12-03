using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public interface IProjectRepository
{
    Task<List<Project>> GetAllAsync(string? search = null);
    Task<List<Project>> GetByCourseAsync(int courseId);
    Task<Project?> GetByIdAsync(int id);
    Task<int> AddAsync(Project p, IReadOnlyList<string> imageUrls);
    Task<bool> UpdateAsync(Project p, IReadOnlyList<string> imageUrls);
    Task<bool> DeleteAsync(int id);
}

public class ProjectRepository : IProjectRepository
{
    private readonly Db _db;
    public ProjectRepository(Db db) => _db = db;

    private const string Select =
        @"select p.id, p.course_id, p.title, p.description, p.tech_stack, p.video_url, p.completed_on, p.created_at,
                 c.code, c.title,
                 (select i.image_url from portfolio.project_image i
                   where i.project_id = p.id order by i.sort_order, i.id limit 1)
          from portfolio.project p
          join portfolio.course c on c.id = p.course_id";

    private static Project Read(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0), CourseId = r.GetInt32(1), Title = r.GetString(2),
        Description = r.GetNullableString(3), TechStack = r.GetNullableString(4), VideoUrl = r.GetNullableString(5),
        CompletedOn = r.IsDBNull(6) ? null : r.GetFieldValue<DateOnly>(6),
        CreatedAt = r.GetDateTime(7), CourseCode = r.GetString(8), CourseTitle = r.GetString(9),
        CoverUrl = r.GetNullableString(10)
    };

    private async Task<List<Project>> QueryAsync(string where, Action<NpgsqlCommand>? bind = null)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + " " + where, conn);
        bind?.Invoke(cmd);
        await using var r = await cmd.ExecuteReaderAsync();
        var list = new List<Project>();
        while (await r.ReadAsync()) list.Add(Read(r));
        return list;
    }

    public Task<List<Project>> GetAllAsync(string? search = null)
        => string.IsNullOrWhiteSpace(search)
            ? QueryAsync("order by c.code, p.title")
            : QueryAsync(@"where p.title ilike @q or p.tech_stack ilike @q or c.code ilike @q or c.title ilike @q
                           order by c.code, p.title",
                         cmd => cmd.Add("q", "%" + search.Trim() + "%"));

    public Task<List<Project>> GetByCourseAsync(int courseId)
        => QueryAsync("where p.course_id = @cid order by p.title", cmd => cmd.Add("cid", courseId));

    public async Task<Project?> GetByIdAsync(int id)
        => (await QueryAsync("where p.id = @id", cmd => cmd.Add("id", id))).FirstOrDefault();

    // ---- ONE TRANSACTION: the project and all of its images are saved together, or not at all ----
    public async Task<int> AddAsync(Project p, IReadOnlyList<string> imageUrls)
    {
        await using var conn = await _db.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            int newId;
            await using (var cmd = new NpgsqlCommand(
                @"insert into portfolio.project (course_id, title, description, tech_stack, video_url, completed_on)
                  values (@cid, @title, @desc, @tech, @video, @done) returning id", conn, tx))
            {
                Bind(cmd, p);
                newId = (int)(await cmd.ExecuteScalarAsync())!;
            }
            await InsertImagesAsync(conn, tx, newId, imageUrls);
            await tx.CommitAsync();
            return newId;
        }
        catch
        {
            await tx.RollbackAsync();   // any failure (e.g. a duplicate URL) => nothing is saved
            throw;                      // the controller turns the PostgresException into a message
        }
    }

    public async Task<bool> UpdateAsync(Project p, IReadOnlyList<string> imageUrls)
    {
        await using var conn = await _db.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();
        try
        {
            int rows;
            await using (var cmd = new NpgsqlCommand(
                @"update portfolio.project
                     set course_id=@cid, title=@title, description=@desc, tech_stack=@tech,
                         video_url=@video, completed_on=@done
                   where id=@id", conn, tx))
            {
                Bind(cmd, p); cmd.Add("id", p.Id);
                rows = await cmd.ExecuteNonQueryAsync();
            }
            if (rows == 0) { await tx.RollbackAsync(); return false; }

            await using (var del = new NpgsqlCommand("delete from portfolio.project_image where project_id=@id", conn, tx))
            {
                del.Add("id", p.Id);
                await del.ExecuteNonQueryAsync();
            }
            await InsertImagesAsync(conn, tx, p.Id, imageUrls);
            await tx.CommitAsync();
            return true;
        }
        catch
        {
            await tx.RollbackAsync();   // the old images come back untouched
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand("delete from portfolio.project where id=@id", conn); // images: ON DELETE CASCADE
        cmd.Add("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void Bind(NpgsqlCommand cmd, Project p)
    {
        cmd.Add("cid", p.CourseId); cmd.Add("title", p.Title.Trim()); cmd.Add("desc", p.Description);
        cmd.Add("tech", p.TechStack); cmd.Add("video", p.VideoUrl); cmd.Add("done", p.CompletedOn);
    }

    private static async Task InsertImagesAsync(NpgsqlConnection conn, NpgsqlTransaction tx, int projectId, IReadOnlyList<string> urls)
    {
        for (int i = 0; i < urls.Count; i++)
        {
            await using var cmd = new NpgsqlCommand(
                "insert into portfolio.project_image (project_id, image_url, sort_order) values (@pid, @url, @ord)", conn, tx);
            cmd.Add("pid", projectId); cmd.Add("url", urls[i]); cmd.Add("ord", i);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
