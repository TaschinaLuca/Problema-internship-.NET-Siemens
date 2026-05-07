using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;
using System.Text.Json;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class ItemRepository : IItemReader
{
    private readonly HttpClient _httpClient; // The given URL cannot be accessed, I got "404: Not Found" when trying to use it (probably a truncation problem)
    private const string ExternalEndpoint = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1...";

    public ItemRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ExternalEndpoint);
            response.EnsureSuccessStatusCode();

            var jsonString = await response.Content.ReadAsStringAsync();

            var items = JsonSerializer.Deserialize<List<Item>>(jsonString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return items ?? new List<Item>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching data: {ex.Message}");
            return new List<Item>();
        }
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        var allItems = await GetAllAsync();
        return allItems.FirstOrDefault(i => i.Id == id);
    }
}