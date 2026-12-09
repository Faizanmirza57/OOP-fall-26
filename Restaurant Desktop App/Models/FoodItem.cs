namespace RestaurantDesktopApp.Models;

public class FoodItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public string DisplayText => $"{Name} - Rs. {Price:N0} (Stock: {Stock})";

    public override string ToString()
    {
        return DisplayText;
    }
}
