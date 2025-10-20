using Dapper;
using Data.Dapper;
using Domain.DTO;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly ISqlConnectionFactory _db;
    public FavoritesController(ISqlConnectionFactory db) => _db = db;

    // GET /api/favorites  -> returnerar bara key-listan (enkelt för UI)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        using var conn = _db.Create();
        var keys = await conn.QueryAsync<string>("SELECT [Key] FROM dbo.Favorite ORDER BY CreatedAt DESC");
        return Ok(keys);
    }

    // POST /api/favorites  body: { key, title?, imageUrl? }
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] FavoriteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Key))
            return BadRequest("Missing key");

        const string sql = @"
         MERGE dbo.Favorite WITH (HOLDLOCK) AS t
         USING (SELECT @Key AS [Key]) AS s
         ON (t.[Key] = s.[Key])
         WHEN MATCHED THEN
             UPDATE SET Title = COALESCE(@Title, t.Title),
                        ImageUrl = COALESCE(@ImageUrl, t.ImageUrl)
         WHEN NOT MATCHED THEN
             INSERT ([Key], Title, ImageUrl) VALUES (@Key, @Title, @ImageUrl);";

        using var conn = _db.Create();
        await conn.ExecuteAsync(sql, new { dto.Key, dto.Title, dto.ImageUrl });
        return NoContent();
    }

    // DELETE /api/favorites/{key}
    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return BadRequest("Missing key");

        using var conn = _db.Create();
        var rows = await conn.ExecuteAsync(
            "DELETE FROM dbo.Favorite WHERE [Key] = @Key", new { Key = key });

        return rows > 0 ? NoContent() : NotFound();
    }
}
