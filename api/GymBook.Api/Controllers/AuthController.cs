using System.Data;
using Dapper;
using GymBook.Api.Models;
using GymBook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymBook.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IDbConnection _db;
    private readonly JwtService _jwt;

    public AuthController(IDbConnection db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(req.Email) ||
                string.IsNullOrWhiteSpace(req.Password) ||
                string.IsNullOrWhiteSpace(req.FullName))
                return BadRequest(new ErrorResponse("Все поля обязательны"));

            if (req.Password.Length < 4)
                return BadRequest(new ErrorResponse("Пароль слишком короткий (мин. 4 символа)"));

            var email = req.Email.Trim().ToLower();
            var exists = await _db.ExecuteScalarAsync<bool>(
                "SELECT EXISTS(SELECT 1 FROM users WHERE email = @Email)",
                new { Email = email });
            if (exists)
                return BadRequest(new ErrorResponse("Email уже занят"));

            var hash = BCrypt.Net.BCrypt.HashPassword(req.Password);
            var userId = await _db.ExecuteScalarAsync<long>(@"
                INSERT INTO users (email, password_hash, full_name)
                VALUES (@Email, @Hash, @FullName)
                RETURNING id",
                new { Email = email, Hash = hash, FullName = req.FullName.Trim() });

            var token = _jwt.GenerateToken(userId, email);
            return Ok(new AuthResponse(token, userId, email, req.FullName.Trim()));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        try
        {
            var email = req.Email?.Trim().ToLower() ?? "";
            var user = await _db.QuerySingleOrDefaultAsync<dynamic>(
                "SELECT id, email, password_hash, full_name FROM users WHERE email = @Email",
                new { Email = email });

            if (user is null)
                return Unauthorized(new ErrorResponse("Неверный email или пароль"));

            string hash = user.password_hash;
            if (!BCrypt.Net.BCrypt.Verify(req.Password, hash))
                return Unauthorized(new ErrorResponse("Неверный email или пароль"));

            long userId = user.id;
            string fullName = user.full_name;

            var token = _jwt.GenerateToken(userId, email);
            return Ok(new AuthResponse(token, userId, email, fullName));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }
}
