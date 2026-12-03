using Npgsql;

namespace portfolio.Data;

/// <summary>Holds the one connection source to Supabase (Postgres). Repositories ask it for connections.</summary>
public class Db
{
    private readonly NpgsqlDataSource _source;

    public Db(IConfiguration config)
    {
        var cs = config.GetConnectionString("Portfolio")
            ?? throw new InvalidOperationException(
                "Connection string 'Portfolio' is missing. Set it with: dotnet user-secrets set \"ConnectionStrings:Portfolio\" \"...\"");
        _source = NpgsqlDataSource.Create(cs);
    }

    public ValueTask<NpgsqlConnection> OpenAsync() => _source.OpenConnectionAsync();
}

internal static class DbExtensions
{
    public static void Add(this NpgsqlCommand cmd, string name, object? value)
        => cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);

    public static string? GetNullableString(this NpgsqlDataReader r, int i)
        => r.IsDBNull(i) ? null : r.GetString(i);
}
