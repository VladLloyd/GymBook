using System.Data;
using Dapper;
using GymBook.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymBook.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IDbConnection _db;

    public UsersController(IDbConnection db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var users = await _db.QueryAsync<UserDto>(@"
                SELECT id AS Id, email AS Email, full_name AS FullName, created_at AS CreatedAt
                FROM users
                ORDER BY id");
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(req.Email) ||
                string.IsNullOrWhiteSpace(req.Password) ||
                string.IsNullOrWhiteSpace(req.FullName))
                return BadRequest(new ErrorResponse("Все поля обязательны"));

            var email = req.Email.Trim().ToLower();
            var exists = await _db.ExecuteScalarAsync<bool>(
                "SELECT EXISTS(SELECT 1 FROM users WHERE email = @Email)",
                new { Email = email });
            if (exists)
                return BadRequest(new ErrorResponse("Email уже занят"));

            var hash = BCrypt.Net.BCrypt.HashPassword(req.Password);
            var id = await _db.ExecuteScalarAsync<long>(@"
                INSERT INTO users (email, password_hash, full_name)
                VALUES (@Email, @Hash, @FullName)
                RETURNING id",
                new { Email = email, Hash = hash, FullName = req.FullName.Trim() });

            return Ok(new { id });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateUserRequest req)
    {
        try
        {
            var user = await _db.QuerySingleOrDefaultAsync<dynamic>(
                "SELECT id, email, password_hash, full_name FROM users WHERE id = @Id",
                new { Id = id });
            if (user is null)
                return NotFound(new ErrorResponse("Пользователь не найден"));

            string newEmail = string.IsNullOrWhiteSpace(req.Email) ? user.email : req.Email.Trim().ToLower();
            string newFullName = string.IsNullOrWhiteSpace(req.FullName) ? user.full_name : req.FullName.Trim();
            string newHash = user.password_hash;

            if (!string.IsNullOrWhiteSpace(req.Password))
                newHash = BCrypt.Net.BCrypt.HashPassword(req.Password);

       
            if (newEmail != user.email)
            {
                var dup = await _db.ExecuteScalarAsync<bool>(
                    "SELECT EXISTS(SELECT 1 FROM users WHERE email = @Email AND id <> @Id)",
                    new { Email = newEmail, Id = id });
                if (dup)
                    return BadRequest(new ErrorResponse("Email уже занят"));
            }

            await _db.ExecuteAsync(@"
                UPDATE users SET email = @Email, password_hash = @Hash, full_name = @FullName
                WHERE id = @Id",
                new { Email = newEmail, Hash = newHash, FullName = newFullName, Id = id });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }


    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            var rows = await _db.ExecuteAsync("DELETE FROM users WHERE id = @Id", new { Id = id });
            if (rows == 0)
                return NotFound(new ErrorResponse("Пользователь не найден"));
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }
}
