using AutoSzerelo.Shared.Models;
using System.Net.Http.Json;

namespace AutoSzerelo.Client.Services;

public class CustomerService
{
    private readonly HttpClient _http;

    public CustomerService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await _http.GetFromJsonAsync<List<Customer>>("api/customers") ?? new List<Customer>();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Customer>($"api/customers/{id}");
    }

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        customer.Id = 0;
        var response = await _http.PostAsJsonAsync("api/customers", customer);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Customer>())!;
    }

    public async Task<bool> UpdateCustomerAsync(int id, Customer customer)
    {
        var response = await _http.PutAsJsonAsync($"api/customers/{id}", customer);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/customers/{id}");
        return response.IsSuccessStatusCode;
    }
}