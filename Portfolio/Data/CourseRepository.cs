using Npgsql;
using portfolio.Models;

namespace portfolio.Data;

public interface ICourseRepository
{
    Task<List<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<int> AddAsync(Course c);
    Task<bool> UpdateAsync(Course c);
    Task<bool> DeleteAsync(int id);
}

public class CourseRepository : ICourseRepository
{
    private readonly Db _db;
    public CourseRepository(Db db) => _db = db;

    private const string Select =
        @"select c.id, c.code, c.title, c.description, c.units, c.year_level, c.created_at,
                 (select count(*) from portfolio.project p where p.course_id = c.id)
          from portfolio.course c";

    private static Course Read(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Code = r.GetString(1), Title = r.GetString(2),
        Description = r.GetNullableString(3), Units = r.GetInt32(4), YearLevel = r.GetInt32(5),
        CreatedAt = r.GetDateTime(6), ProjectCount = (int)r.GetInt64(7)
    };

    public async Task<List<Course>> GetAllAsync()
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + " order by c.year_level, c.code", conn);
        await using var r = await cmd.ExecuteReaderAsync();
        var list = new List<Course>();
        while (await r.ReadAsync()) list.Add(Read(r));
        return list;
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(Select + " where c.id = @id", conn);
        cmd.Add("id", id);
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Read(r) : null;
    }

    public async Task<int> AddAsync(Course c)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            @"insert into portfolio.course (code, title, description, units, year_level)
              values (@code, @title, @desc, @units, @year) returning id", conn);
        cmd.Add("code", c.Code.Trim()); cmd.Add("title", c.Title.Trim()); cmd.Add("desc", c.Description);
        cmd.Add("units", c.Units); cmd.Add("year", c.YearLevel);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<bool> UpdateAsync(Course c)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            @"update portfolio.course
                 set code=@code, title=@title, description=@desc, units=@units, year_level=@year
               where id=@id", conn);
        cmd.Add("id", c.Id); cmd.Add("code", c.Code.Trim()); cmd.Add("title", c.Title.Trim());
        cmd.Add("desc", c.Description); cmd.Add("units", c.Units); cmd.Add("year", c.YearLevel);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var conn = await _db.OpenAsync();
        await using var cmd = new NpgsqlCommand("delete from portfolio.course where id=@id", conn);
        cmd.Add("id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;   // throws 23503 if projects still use it (ON DELETE RESTRICT)
    }
}
