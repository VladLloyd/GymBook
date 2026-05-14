using System.Data;
using System.Security.Claims;
using Dapper;
using GymBook.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace GymBook.Api.Controllers;

[ApiController]
[Route("api/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IDbConnection _db;

    public RegistrationsController(IDbConnection db) => _db = db;

   
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var list = await _db.QueryAsync<RegistrationDto>(@"
                SELECT r.id AS Id,
                       r.user_id AS UserId,
                       u.full_name AS UserName,
                       u.email AS UserEmail,
                       r.training_id AS TrainingId,
                       t.training_name AS TrainingName,
                       t.trainer_name AS TrainerName,
                       t.starts_at AS StartsAt,
                       r.created_at AS CreatedAt
                FROM registrations r
                JOIN users u ON u.id = r.user_id
                JOIN trainings t ON t.id = r.training_id
                ORDER BY t.starts_at");
            return Ok(list);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMy()
    {
        try
        {
            var userIdStr = User.FindFirstValue("user_id");
            if (!long.TryParse(userIdStr, out var userId))
                return Unauthorized(new ErrorResponse("Невалидный токен"));

            var list = await _db.QueryAsync<RegistrationDto>(@"
                SELECT r.id AS Id,
                       r.user_id AS UserId,
                       u.full_name AS UserName,
                       u.email AS UserEmail,
                       r.training_id AS TrainingId,
                       t.training_name AS TrainingName,
                       t.trainer_name AS TrainerName,
                       t.starts_at AS StartsAt,
                       r.created_at AS CreatedAt
                FROM registrations r
                JOIN users u ON u.id = r.user_id
                JOIN trainings t ON t.id = r.training_id
                WHERE r.user_id = @UserId
                ORDER BY t.starts_at",
                new { UserId = userId });

            return Ok(list);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegistrationRequest req)
    {
        try
        {
            var id = await _db.ExecuteScalarAsync<long>(
                "SELECT sp_register_user_to_training(@UserId, @TrainingId)",
                new { UserId = req.UserId, TrainingId = req.TrainingId });
            return Ok(new { id });
        }
        catch (PostgresException ex) when (ex.MessageText.Contains("уже записан") ||
                                            ex.MessageText.Contains("не найден"))
        {
            return BadRequest(new ErrorResponse(ex.MessageText));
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
            var rows = await _db.ExecuteAsync("DELETE FROM registrations WHERE id = @Id", new { Id = id });
            if (rows == 0)
                return NotFound(new ErrorResponse("Запись не найдена"));
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }
}
