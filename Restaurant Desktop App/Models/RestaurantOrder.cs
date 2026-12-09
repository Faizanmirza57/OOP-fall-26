namespace RestaurantDesktopApp.Models;

public class RestaurantOrder
{
    public int OrderNumber { get; set; }
    public string CustomerName { get; set; } = "";
    public DateTime OrderDate { get; set; }
    public List<CartItem> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal FinalTotal { get; set; }
}
