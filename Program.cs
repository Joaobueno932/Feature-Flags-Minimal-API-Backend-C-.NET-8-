using Dapper;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Feature Flags API");

app.MapGet("/flags", async () =>
{
    using var con = new SqliteConnection("Data Source=flags.db");
    await con.ExecuteAsync("CREATE TABLE IF NOT EXISTS flag (key TEXT PRIMARY KEY, enabled INT)");
    var flags = await con.QueryAsync<Flag>("SELECT key, enabled FROM flag");
    return flags.Select(f => new { f.Key, Enabled = f.Enabled == 1 });
});

app.MapPost("/flags", async (Flag f) =>
{
    using var con = new SqliteConnection("Data Source=flags.db");
    await con.ExecuteAsync("CREATE TABLE IF NOT EXISTS flag (key TEXT PRIMARY KEY, enabled INT)");
    await con.ExecuteAsync("INSERT OR REPLACE INTO flag(key,enabled) VALUES (@Key,@Enabled)",
        new { f.Key, Enabled = f.Enabled ? 1 : 0 });
    return Results.Ok();
});

app.Run();

record Flag(string Key, bool Enabled);
