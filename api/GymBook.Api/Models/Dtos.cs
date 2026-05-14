namespace GymBook.Api.Models;

public record RegisterRequest(string Email, string Password, string FullName);
public record LoginRequest(string Email, string Password);
public record CreateUserRequest(string Email, string Password, string FullName);
public record UpdateUserRequest(string? Email, string? Password, string? FullName);
public record CreateTrainingRequest(string TrainingName, string TrainerName, DateTime StartsAt);
public record UpdateTrainingRequest(string TrainingName, string TrainerName, DateTime StartsAt);
public record CreateRegistrationRequest(long UserId, long TrainingId);

public record AuthResponse(string AccessToken, long UserId, string Email, string FullName);
public record ErrorResponse(string Error);

public record UserDto(long Id, string Email, string FullName, DateTime CreatedAt);

public record TrainingDto(
    long Id,
    string TrainingName,
    string TrainerName,
    DateTime StartsAt,
    int RegisteredCount);

public record RegistrationDto(
    long Id,
    long UserId,
    string UserName,
    string UserEmail,
    long TrainingId,
    string TrainingName,
    string TrainerName,
    DateTime StartsAt,
    DateTime CreatedAt);
