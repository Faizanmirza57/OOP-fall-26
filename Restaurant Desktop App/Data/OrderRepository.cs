using System.Text.Json;
using RestaurantDesktopApp.Models;

namespace RestaurantDesktopApp.Data;

public class OrderRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public OrderRepository(string dataFolder)
    {
        Directory.CreateDirectory(dataFolder);
        _filePath = Path.Combine(dataFolder, "orders.json");
    }

    public List<RestaurantOrder> LoadAll()
    {
        if (!File.Exists(_filePath)) return new List<RestaurantOrder>();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<RestaurantOrder>>(json) ?? new List<RestaurantOrder>();
    }

    public void SaveAll(List<RestaurantOrder> orders)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        string json = JsonSerializer.Serialize(orders, _options);
        File.WriteAllText(_filePath, json);
    }
}
