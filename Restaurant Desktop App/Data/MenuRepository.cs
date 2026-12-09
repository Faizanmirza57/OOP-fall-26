using System.Text.Json;
using RestaurantDesktopApp.Models;

namespace RestaurantDesktopApp.Data;

public class MenuRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public MenuRepository(string dataFolder)
    {
        Directory.CreateDirectory(dataFolder);
        _filePath = Path.Combine(dataFolder, "menu.json");

        if (!File.Exists(_filePath))
        {
            SaveAll(new List<FoodItem>
            {
                new() { Id = 1, Name = "Chicken Burger", Price = 650, Stock = 20 },
                new() { Id = 2, Name = "Beef Burger", Price = 850, Stock = 15 },
                new() { Id = 3, Name = "Pizza", Price = 1800, Stock = 10 },
                new() { Id = 4, Name = "French Fries", Price = 350, Stock = 30 },
                new() { Id = 5, Name = "Cold Drink", Price = 150, Stock = 40 }
            });
        }
    }

    public List<FoodItem> LoadAll()
    {
        if (!File.Exists(_filePath)) return new List<FoodItem>();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<FoodItem>>(json) ?? new List<FoodItem>();
    }

    public void SaveAll(List<FoodItem> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        string json = JsonSerializer.Serialize(items, _options);
        File.WriteAllText(_filePath, json);
    }
}
