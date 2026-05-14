using System.Data;
using Dapper;
using GymBook.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymBook.Api.Controllers;

[ApiController]
[Route("api/trainings")]
public class TrainingsController : ControllerBase
{
    private readonly IDbConnection _db;

    public TrainingsController(IDbConnection db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var list = await _db.QueryAsync<TrainingDto>(@"
                SELECT t.id AS Id,
                       t.training_name AS TrainingName,
                       t.trainer_name AS TrainerName,
                       t.starts_at AS StartsAt,
                       COUNT(r.id)::int AS RegisteredCount
                FROM trainings t
                LEFT JOIN registrations r ON r.training_id = t.id
                GROUP BY t.id
                ORDER BY t.starts_at");
            return Ok(list);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTrainingRequest req)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(req.TrainingName) ||
                string.IsNullOrWhiteSpace(req.TrainerName))
                return BadRequest(new ErrorResponse("Название и тренер обязательны"));

            var id = await _db.ExecuteScalarAsync<long>(@"
                INSERT INTO trainings (training_name, trainer_name, starts_at)
                VALUES (@TrainingName, @TrainerName, @StartsAt)
                RETURNING id",
                new
                {
                    TrainingName = req.TrainingName.Trim(),
                    TrainerName = req.TrainerName.Trim(),
                    StartsAt = req.StartsAt
                });

            return Ok(new { id });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateTrainingRequest req)
    {
        try
        {
            var rows = await _db.ExecuteAsync(@"
                UPDATE trainings
                SET training_name = @TrainingName,
                    trainer_name = @TrainerName,
                    starts_at = @StartsAt
                WHERE id = @Id",
                new
                {
                    Id = id,
                    TrainingName = req.TrainingName.Trim(),
                    TrainerName = req.TrainerName.Trim(),
                    StartsAt = req.StartsAt
                });

            if (rows == 0)
                return NotFound(new ErrorResponse("Тренировка не найдена"));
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
            var rows = await _db.ExecuteAsync("DELETE FROM trainings WHERE id = @Id", new { Id = id });
            if (rows == 0)
                return NotFound(new ErrorResponse("Тренировка не найдена"));
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponse(ex.Message));
        }
    }
}
