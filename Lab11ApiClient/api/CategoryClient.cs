using System.Net.Http.Json;
using Lab11Api.models;

namespace Lab11ApiClient.api;

public class CategoryClient
{
    private HttpClient client;

    public CategoryClient(HttpClient client)
    {
        this.client = client;
    }

    public async Task<List<Category>> Load() =>
        await client.GetFromJsonAsync<List<Category>>("api/categories") ?? new List<Category>();

    public async Task<Category> Get(short id) =>
        await client.GetFromJsonAsync<Category>($"api/categories/{id}") ?? throw new Exception("category not found");

    public async Task Create(Category category)
    {
        using HttpResponseMessage response = await client.PostAsJsonAsync("api/categories", category);
        await Check(response);
    }

    public async Task Update(Category category)
    {
        using HttpResponseMessage response = await client.PutAsJsonAsync($"api/categories/{category.Id}", category);
        await Check(response);
    }

    public async Task Delete(short id)
    {
        using HttpResponseMessage response = await client.DeleteAsync($"api/categories/{id}");
        await Check(response);
    }

    private async Task Check(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
            throw new Exception($"HTTP {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
    }
}
