using RestaurantDesktopApp.Data;
using RestaurantDesktopApp.Models;

namespace RestaurantDesktopApp.Services;

public class RestaurantService
{
    private readonly MenuRepository _menuRepository;
    private readonly OrderRepository _orderRepository;

    public RestaurantService(MenuRepository menuRepository, OrderRepository orderRepository)
    {
        _menuRepository = menuRepository;
        _orderRepository = orderRepository;
    }

    public List<FoodItem> GetMenu()
    {
        return _menuRepository.LoadAll().OrderBy(item => item.Name).ToList();
    }

    public List<RestaurantOrder> GetOrders()
    {
        return _orderRepository.LoadAll().OrderByDescending(order => order.OrderDate).ToList();
    }

    public void AddFood(string name, decimal price, int stock)
    {
        ValidateFood(name, price, stock);

        List<FoodItem> menu = _menuRepository.LoadAll();
        if (menu.Any(item => item.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("A food item with this name already exists.");

        int nextId = menu.Count == 0 ? 1 : menu.Max(item => item.Id) + 1;
        menu.Add(new FoodItem { Id = nextId, Name = name.Trim(), Price = price, Stock = stock });
        _menuRepository.SaveAll(menu);
    }

    public void UpdateFood(int id, string name, decimal price, int stock)
    {
        ValidateFood(name, price, stock);

        List<FoodItem> menu = _menuRepository.LoadAll();
        FoodItem? item = menu.FirstOrDefault(food => food.Id == id);
        if (item == null) throw new InvalidOperationException("Food item was not found.");

        if (menu.Any(food => food.Id != id && food.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Another food item already uses this name.");

        item.Name = name.Trim();
        item.Price = price;
        item.Stock = stock;
        _menuRepository.SaveAll(menu);
    }

    public void DeleteFood(int id)
    {
        List<FoodItem> menu = _menuRepository.LoadAll();
        FoodItem? item = menu.FirstOrDefault(food => food.Id == id);
        if (item == null) throw new InvalidOperationException("Food item was not found.");

        menu.Remove(item);
        _menuRepository.SaveAll(menu);
    }

    public RestaurantOrder PlaceOrder(string customerName, List<CartItem> cart)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new InvalidOperationException("Please enter the customer name.");
        if (cart.Count == 0)
            throw new InvalidOperationException("The cart is empty.");

        List<FoodItem> menu = _menuRepository.LoadAll();
        decimal subtotal = 0;
        List<CartItem> confirmedItems = new();

        foreach (CartItem cartItem in cart)
        {
            FoodItem? food = menu.FirstOrDefault(item => item.Id == cartItem.FoodItemId);
            if (food == null) throw new InvalidOperationException($"{cartItem.FoodName} is no longer on the menu.");
            if (cartItem.Quantity <= 0 || cartItem.Quantity > food.Stock)
                throw new InvalidOperationException($"Not enough stock for {food.Name}. Available stock: {food.Stock}.");

            food.Stock -= cartItem.Quantity;
            confirmedItems.Add(new CartItem
            {
                FoodItemId = food.Id,
                FoodName = food.Name,
                UnitPrice = food.Price,
                Quantity = cartItem.Quantity
            });
            subtotal += food.Price * cartItem.Quantity;
        }

        decimal discountRate = subtotal >= 5000 ? 0.15m
            : subtotal >= 3000 ? 0.10m
            : subtotal >= 1500 ? 0.05m : 0m;
        decimal discount = Math.Round(subtotal * discountRate, 2);

        List<RestaurantOrder> orders = _orderRepository.LoadAll();
        int nextOrderNumber = orders.Count == 0 ? 1001 : orders.Max(order => order.OrderNumber) + 1;

        RestaurantOrder newOrder = new()
        {
            OrderNumber = nextOrderNumber,
            CustomerName = customerName.Trim(),
            OrderDate = DateTime.Now,
            Items = confirmedItems,
            Subtotal = subtotal,
            Discount = discount,
            FinalTotal = subtotal - discount
        };

        _menuRepository.SaveAll(menu);
        orders.Add(newOrder);
        _orderRepository.SaveAll(orders);
        return newOrder;
    }

    private static void ValidateFood(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Enter a food name.");
        if (price <= 0) throw new InvalidOperationException("Price must be greater than zero.");
        if (stock < 0) throw new InvalidOperationException("Stock cannot be negative.");
    }
}
