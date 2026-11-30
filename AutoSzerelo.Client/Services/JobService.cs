using AutoSzerelo.Shared.Models;
using System.Net.Http.Json;

namespace AutoSzerelo.Client.Services;

public class JobService
{
    private readonly HttpClient _http;

    public JobService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Job>> GetAllJobsAsync()
    {
        return await _http.GetFromJsonAsync<List<Job>>("api/jobs") ?? new List<Job>();
    }

    public async Task<Job?> GetJobByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Job>($"api/jobs/{id}");
    }

    public async Task<Job> CreateJobAsync(Job job)
    {
        var response = await _http.PostAsJsonAsync("api/jobs", job);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Job>())!;
    }

    public async Task<bool> UpdateJobAsync(int id, Job job)
    {
        var response = await _http.PutAsJsonAsync($"api/jobs/{id}", job);
        return response.IsSuccessStatusCode;
    }

    public async Task DeleteJobAsync(int id)
    {
        await _http.DeleteAsync($"api/jobs/{id}");
    }
    
    public async Task<double> CalculateEstimationAsync(Job job)
    {
        var response = await _http.PostAsJsonAsync("api/jobestimation/calculate", job);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<double>();
    }
    
    public async Task<List<Job>> GetScheduleAsync(DateTime startDate, DateTime endDate)
    {
        var url = $"api/schedule?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        return await _http.GetFromJsonAsync<List<Job>>(url) ?? new List<Job>();
    }
}