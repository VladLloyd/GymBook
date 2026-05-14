using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GymBook.Desktop.Models;

namespace GymBook.Desktop.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions _opts = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ApiClient()
    {
        _http = new HttpClient { BaseAddress = new Uri(App.ApiBaseUrl) };
        _http.Timeout = TimeSpan.FromSeconds(15);
    }

    private async Task<T> GetAsync<T>(string url)
    {
        var resp = await _http.GetAsync(url);
        var body = await resp.Content.ReadAsStringAsync();
        EnsureOk(resp, body);
        if (string.IsNullOrWhiteSpace(body))
            throw new Exception("Сервер вернул пустой ответ");
        try
        {
            return JsonSerializer.Deserialize<T>(body, _opts)!;
        }
        catch (Exception ex)
        {
            throw new Exception($"Ошибка чтения ответа: {ex.Message}\n\nТело: {body.Substring(0, Math.Min(200, body.Length))}");
        }
    }

    private async Task PostAsync(string url, object body)
    {
        var json = JsonSerializer.Serialize(body, _opts);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync(url, content);
        var respBody = await resp.Content.ReadAsStringAsync();
        EnsureOk(resp, respBody);
    }

    private async Task PutAsync(string url, object body)
    {
        var json = JsonSerializer.Serialize(body, _opts);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var resp = await _http.PutAsync(url, content);
        var respBody = await resp.Content.ReadAsStringAsync();
        EnsureOk(resp, respBody);
    }

    private async Task DeleteAsync(string url)
    {
        var resp = await _http.DeleteAsync(url);
        var body = await resp.Content.ReadAsStringAsync();
        EnsureOk(resp, body);
    }

    private static void EnsureOk(HttpResponseMessage r, string body)
    {
        if (r.IsSuccessStatusCode) return;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
                throw new Exception(err.GetString());
        }
        catch (Exception ex) when (ex is not JsonException) { throw; }
        catch { }
        throw new Exception($"{(int)r.StatusCode}: {body}");
    }

    public Task<List<UserDto>> GetUsers() => GetAsync<List<UserDto>>("users");
    public Task CreateUser(string email, string password, string fullName) =>
        PostAsync("users", new { email, password, fullName });
    public Task UpdateUser(long id, string? email, string? password, string? fullName) =>
        PutAsync($"users/{id}", new { email, password, fullName });
    public Task DeleteUser(long id) => DeleteAsync($"users/{id}");

    public Task<List<TrainingDto>> GetTrainings() => GetAsync<List<TrainingDto>>("trainings");
    public Task CreateTraining(string trainingName, string trainerName, DateTime startsAt) =>
        PostAsync("trainings", new { trainingName, trainerName, startsAt });
    public Task UpdateTraining(long id, string trainingName, string trainerName, DateTime startsAt) =>
        PutAsync($"trainings/{id}", new { trainingName, trainerName, startsAt });
    public Task DeleteTraining(long id) => DeleteAsync($"trainings/{id}");

    public Task<List<RegistrationDto>> GetRegistrations() => GetAsync<List<RegistrationDto>>("registrations");
    public Task CreateRegistration(long userId, long trainingId) =>
        PostAsync("registrations", new { userId, trainingId });
    public Task DeleteRegistration(long id) => DeleteAsync($"registrations/{id}");
}