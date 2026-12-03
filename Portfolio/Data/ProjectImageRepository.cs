using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public interface IProjectImageRepository
{
    Task<List<ProjectImage>> GetByProjectAsync(int projectId);
    Task<ProjectImage?> GetByIdAsync(int id);
    Task<int> AddAsync(ProjectImage img);
    Task<bool> UpdateAsync(ProjectImage img);
    Task<bool> DeleteAsync(int id);
}

public class ProjectImageRepository : IProjectImageRepository
{
    private readonly Db _db;
    public ProjectImageRepository(Db db) => _db = db;

    private const string Select =
        @"select i.id, i.project_id, i.image_url, i.sort_order, p.title
          from portfolio.project_image i join portfolio.project p on p.id = i.project_id";

    private static ProjectImage Read(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0), ProjectId = r.GetInt32(1), ImageUrl = r.GetString(2),
        SortOrder = r.GetInt32(3), ProjectTitle = r.GetString(4)
    };

    public async Task<List<ProjectImage>> GetByProjectAsync(int projectId)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + " where i.project_id=@pid order by i.sort_order, i.id", conn);
        cmd.Add("pid", projectId);
        await using var r = await cmd.ExecuteReaderAsync();
        var list = new List<ProjectImage>();
        while (await r.ReadAsync()) list.Add(Read(r));
        return list;
    }

    public async Task<ProjectImage?> GetByIdAsync(int id)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + " where i.id=@id", conn);
        cmd.Add("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Read(r) : null;
    }

    public async Task<int> AddAsync(ProjectImage img)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "insert into portfolio.project_image (project_id, image_url, sort_order) values (@pid,@url,@ord) returning id", conn);
        cmd.Add("pid", img.ProjectId); cmd.Add("url", img.ImageUrl.Trim()); cmd.Add("ord", img.SortOrder);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(ProjectImage img)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "update portfolio.project_image set image_url=@url, sort_order=@ord where id=@id", conn);
        cmd.Add("id", img.Id); cmd.Add("url", img.ImageUrl.Trim()); cmd.Add("ord", img.SortOrder);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand("delete from portfolio.project_image where id=@id", conn);
        cmd.Add("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
