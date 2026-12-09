namespace RestaurantDesktopApp.Models;

public class CartItem
{
    public int FoodItemId { get; set; }
    public string FoodName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
