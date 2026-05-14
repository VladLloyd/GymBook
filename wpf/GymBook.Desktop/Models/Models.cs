namespace GymBook.Desktop.Models;

public class UserDto
{
    public long Id { get; set; }
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class TrainingDto
{
    public long Id { get; set; }
    public string TrainingName { get; set; } = "";
    public string TrainerName { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public int RegisteredCount { get; set; }
    public string Display => $"{StartsAt:dd.MM HH:mm}  ·  {TrainingName}  ·  {TrainerName}";
}

public class RegistrationDto
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string UserName { get; set; } = "";
    public string UserEmail { get; set; } = "";
    public long TrainingId { get; set; }
    public string TrainingName { get; set; } = "";
    public string TrainerName { get; set; } = "";
    public DateTime StartsAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
