using RestaurantDesktopApp.Data;
using RestaurantDesktopApp.Models;
using RestaurantDesktopApp.Services;

namespace RestaurantDesktopApp.Forms;

public class MainForm : Form
{
    private readonly RestaurantService _service;
    private readonly Panel _workspace = new();
    private readonly Panel _sidebar = new();
    private readonly List<CartItem> _cart = new();
    private readonly Dictionary<string, Panel> _pages = new();

    private DataGridView _menuGrid = new();
    private DataGridView _cartGrid = new();
    private DataGridView _ordersGrid = new();
    private TextBox _foodNameBox = new();
    private TextBox _menuSearchBox = new();
    private NumericUpDown _foodPriceBox = new();
    private NumericUpDown _foodStockBox = new();
    private ComboBox _foodCombo = new();
    private TextBox _customerNameBox = new();
    private NumericUpDown _quantityBox = new();
    private Label _cartTotalLabel = new();
    private Label _homeSummaryLabel = new();
    private int? _selectedFoodId;
    private bool _adminLoggedIn;
    private bool _refreshingMenuGrid;

    private readonly Color _navy = Color.FromArgb(31, 50, 78);
    private readonly Color _blue = Color.FromArgb(35, 105, 170);
    private readonly Color _lightBackground = Color.FromArgb(245, 247, 250);

    public MainForm()
    {
        string dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RestaurantManagementSystem");

        _service = new RestaurantService(
            new MenuRepository(dataFolder),
            new OrderRepository(dataFolder));

        Text = "Restaurant Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 680);
        Size = new Size(1200, 780);
        BackColor = _lightBackground;
        Font = new Font("Segoe UI", 9.5F);

        BuildMainLayout();
        BuildHomePage();
        BuildMenuPage();
        BuildOrderPage();
        BuildHistoryPage();
        ShowPage("Home");
        RefreshAllData();
    }

    private void BuildMainLayout()
    {
        Panel header = new()
        {
            Dock = DockStyle.Top,
            Height = 76,
            BackColor = _navy
        };

        Label appTitle = new()
        {
            Text = "RESTAURANT MANAGEMENT SYSTEM",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 12)
        };
        Label subtitle = new()
        {
            Text = "Restaurant operations, menu and customer orders",
            ForeColor = Color.FromArgb(215, 225, 238),
            AutoSize = true,
            Location = new Point(27, 45)
        };
        header.Controls.Add(appTitle);
        header.Controls.Add(subtitle);

        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 205;
        _sidebar.BackColor = Color.White;
        _sidebar.Padding = new Padding(12, 18, 12, 12);

        FlowLayoutPanel nav = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };
        nav.Controls.Add(CreateNavButton("Home", () => ShowPage("Home")));
        nav.Controls.Add(CreateNavButton("Manage Menu", () => ShowPage("Menu")));
        nav.Controls.Add(CreateNavButton("Customer Order", () => ShowPage("Order")));
        nav.Controls.Add(CreateNavButton("Order History", () => ShowPage("History")));
        nav.Controls.Add(CreateNavButton("Admin Login", AdminLogin));
        nav.Controls.Add(CreateNavButton("Logout", Logout));
        _sidebar.Controls.Add(nav);

        _workspace.Dock = DockStyle.Fill;
        _workspace.Padding = new Padding(20);
        Controls.Add(_workspace);
        Controls.Add(_sidebar);
        Controls.Add(header);
    }

    private Button CreateNavButton(string text, Action action)
    {
        Button button = new()
        {
            Text = text,
            Width = 178,
            Height = 45,
            Margin = new Padding(0, 0, 0, 9),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(240, 243, 247),
            ForeColor = _navy,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        return button;
    }

    private void BuildHomePage()
    {
        Panel page = CreatePage();
        Label welcome = new()
        {
            Text = "Welcome to your restaurant",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = _navy,
            AutoSize = true,
            Location = new Point(28, 30)
        };
        Label message = new()
        {
            Text = "Choose an area to get started. Administrators can manage the menu and review orders.",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.DimGray,
            AutoSize = true,
            Location = new Point(32, 82)
        };

        Button adminButton = CreateActionButton("ADMIN LOGIN", _blue, AdminLogin);
        adminButton.Location = new Point(35, 145);
        adminButton.Size = new Size(220, 65);
        Button customerButton = CreateActionButton("START CUSTOMER ORDER", Color.FromArgb(36, 142, 105), () => ShowPage("Order"));
        customerButton.Location = new Point(275, 145);
        customerButton.Size = new Size(250, 65);

        _homeSummaryLabel = new Label
        {
            AutoSize = false,
            Location = new Point(35, 245),
            Size = new Size(760, 100),
            Font = new Font("Segoe UI", 12),
            ForeColor = _navy,
            BackColor = Color.White,
            Padding = new Padding(18)
        };

        page.Controls.Add(welcome);
        page.Controls.Add(message);
        page.Controls.Add(adminButton);
        page.Controls.Add(customerButton);
        page.Controls.Add(_homeSummaryLabel);
        AddPage("Home", page);
    }

    private void BuildMenuPage()
    {
        Panel page = CreatePage();
        Label title = CreatePageTitle("Menu Management");
        title.Location = new Point(20, 12);

        FlowLayoutPanel inputPanel = new()
        {
            Location = new Point(22, 62),
            Size = new Size(900, 105),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        _foodNameBox = new TextBox { Width = 210, Font = Font };
        _foodPriceBox = new NumericUpDown { Width = 145, Maximum = 1000000, Minimum = 1, DecimalPlaces = 2, ThousandsSeparator = true };
        _foodStockBox = new NumericUpDown { Width = 120, Maximum = 100000, Minimum = 0, ThousandsSeparator = true };
        _menuSearchBox = new TextBox { Width = 190, Font = Font };
        _menuSearchBox.TextChanged += (_, _) => RefreshMenuGrid();
        inputPanel.Controls.Add(CreateFieldPanel("Food name", _foodNameBox, 225));
        inputPanel.Controls.Add(CreateFieldPanel("Price (Rs.)", _foodPriceBox, 155));
        inputPanel.Controls.Add(CreateFieldPanel("Available stock", _foodStockBox, 130));
        inputPanel.Controls.Add(CreateFieldPanel("Search menu", _menuSearchBox, 195));

        FlowLayoutPanel buttons = new()
        {
            Location = new Point(22, 172),
            Size = new Size(900, 48),
            FlowDirection = FlowDirection.LeftToRight
        };
        buttons.Controls.Add(CreateActionButton("Add Food", _blue, AddFood));
        buttons.Controls.Add(CreateActionButton("Update Selected", Color.FromArgb(190, 125, 35), UpdateFood));
        buttons.Controls.Add(CreateActionButton("Delete Selected", Color.FromArgb(180, 65, 65), DeleteFood));
        buttons.Controls.Add(CreateActionButton("Clear", Color.FromArgb(105, 115, 128), ClearFoodFields));

        _menuGrid = CreateGrid();
        _menuGrid.Columns.Add("Id", "ID");
        _menuGrid.Columns.Add("Name", "Food Name");
        _menuGrid.Columns.Add("Price", "Price (Rs.)");
        _menuGrid.Columns.Add("Stock", "Available Stock");
        _menuGrid.Columns[0].Visible = false;
        _menuGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _menuGrid.Columns[2].Width = 180;
        _menuGrid.Columns[3].Width = 180;
        _menuGrid.Location = new Point(22, 235);
        _menuGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _menuGrid.Size = new Size(900, 390);
        _menuGrid.SelectionChanged += MenuGrid_SelectionChanged;

        page.Controls.Add(title);
        page.Controls.Add(inputPanel);
        page.Controls.Add(buttons);
        page.Controls.Add(_menuGrid);
        AddPage("Menu", page);
    }

    private void BuildOrderPage()
    {
        Panel page = CreatePage();
        Label title = CreatePageTitle("Customer Order");
        title.Location = new Point(20, 12);

        FlowLayoutPanel top = new()
        {
            Location = new Point(22, 65),
            Size = new Size(930, 105),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        _customerNameBox = new TextBox { Width = 190, Font = Font };
        _foodCombo = new ComboBox { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList, Font = Font };
        _quantityBox = new NumericUpDown { Width = 85, Minimum = 1, Maximum = 1000, Value = 1 };
        top.Controls.Add(CreateFieldPanel("Customer name", _customerNameBox, 205));
        top.Controls.Add(CreateFieldPanel("Select food", _foodCombo, 285));
        top.Controls.Add(CreateFieldPanel("Quantity", _quantityBox, 100));
        Button addToCart = CreateActionButton("Add to Cart", _blue, AddToCart);
        addToCart.Margin = new Padding(12, 22, 0, 0);
        addToCart.Width = 135;
        top.Controls.Add(addToCart);

        _cartGrid = CreateGrid();
        _cartGrid.Columns.Add("Food", "Food Item");
        _cartGrid.Columns.Add("Quantity", "Quantity");
        _cartGrid.Columns.Add("UnitPrice", "Unit Price");
        _cartGrid.Columns.Add("Total", "Item Total");
        _cartGrid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _cartGrid.Columns[1].Width = 120;
        _cartGrid.Columns[2].Width = 160;
        _cartGrid.Columns[3].Width = 160;
        _cartGrid.Location = new Point(22, 185);
        _cartGrid.Size = new Size(930, 340);
        _cartGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        Panel bottom = new()
        {
            Dock = DockStyle.Bottom,
            Height = 82,
            BackColor = Color.White
        };
        Button remove = CreateActionButton("Remove Selected", Color.FromArgb(180, 65, 65), RemoveCartItem);
        remove.Location = new Point(10, 20);
        Button clear = CreateActionButton("Clear Cart", Color.FromArgb(105, 115, 128), ClearCart);
        clear.Location = new Point(160, 20);
        _cartTotalLabel = new Label
        {
            Text = "Subtotal: Rs. 0",
            AutoSize = true,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = _navy,
            Location = new Point(430, 25)
        };
        Button placeOrder = CreateActionButton("Confirm Order", Color.FromArgb(36, 142, 105), PlaceOrder);
        placeOrder.Location = new Point(730, 18);
        placeOrder.Size = new Size(180, 45);
        bottom.Controls.Add(remove);
        bottom.Controls.Add(clear);
        bottom.Controls.Add(_cartTotalLabel);
        bottom.Controls.Add(placeOrder);

        page.Controls.Add(title);
        page.Controls.Add(top);
        page.Controls.Add(_cartGrid);
        page.Controls.Add(bottom);
        AddPage("Order", page);
    }

    private void BuildHistoryPage()
    {
        Panel page = CreatePage();
        Label title = CreatePageTitle("Order History");
        title.Location = new Point(20, 12);
        Label note = new()
        {
            Text = "All confirmed customer orders are saved automatically.",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(24, 55)
        };

        _ordersGrid = CreateGrid();
        _ordersGrid.Columns.Add("Number", "Order #");
        _ordersGrid.Columns.Add("Customer", "Customer Name");
        _ordersGrid.Columns.Add("Date", "Date / Time");
        _ordersGrid.Columns.Add("Subtotal", "Subtotal");
        _ordersGrid.Columns.Add("Discount", "Discount");
        _ordersGrid.Columns.Add("Final", "Final Bill");
        _ordersGrid.Columns[0].Width = 100;
        _ordersGrid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _ordersGrid.Columns[2].Width = 190;
        for (int i = 3; i < 6; i++) _ordersGrid.Columns[i].Width = 135;
        _ordersGrid.Location = new Point(22, 90);
        _ordersGrid.Size = new Size(930, 535);
        _ordersGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        page.Controls.Add(title);
        page.Controls.Add(note);
        page.Controls.Add(_ordersGrid);
        AddPage("History", page);
    }

    private Panel CreatePage()
    {
        return new Panel { Dock = DockStyle.Fill, BackColor = _lightBackground, Visible = false };
    }

    private void AddPage(string name, Panel page)
    {
        _pages[name] = page;
        _workspace.Controls.Add(page);
    }

    private void ShowPage(string name)
    {
        if ((name == "Menu" || name == "History") && !_adminLoggedIn)
        {
            MessageBox.Show("Please login as administrator to access this page.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        foreach (Panel page in _pages.Values) page.Visible = false;
        if (_pages.TryGetValue(name, out Panel? selectedPage)) selectedPage.Visible = true;

        if (name == "Menu") RefreshMenuGrid();
        if (name == "Order") RefreshFoodCombo();
        if (name == "History") RefreshOrdersGrid();
        if (name == "Home") RefreshHomeSummary();
    }

    private void AdminLogin()
    {
        using LoginForm login = new();
        if (login.ShowDialog(this) != DialogResult.OK) return;

        if (login.Username == "admin" && login.Password == "1234")
        {
            _adminLoggedIn = true;
            MessageBox.Show("Login successful. Welcome, Administrator!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowPage("Menu");
        }
        else
        {
            MessageBox.Show("Incorrect username or password. Please try again.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Logout()
    {
        _adminLoggedIn = false;
        ShowPage("Home");
        MessageBox.Show("You have been logged out.", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void AddFood()
    {
        try
        {
            _service.AddFood(_foodNameBox.Text, _foodPriceBox.Value, (int)_foodStockBox.Value);
            ClearFoodFields();
            RefreshAllData();
            MessageBox.Show("Food item added successfully.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void UpdateFood()
    {
        if (_selectedFoodId == null)
        {
            ShowError("Select a food item from the table first.");
            return;
        }

        try
        {
            _service.UpdateFood(_selectedFoodId.Value, _foodNameBox.Text, _foodPriceBox.Value, (int)_foodStockBox.Value);
            ClearFoodFields();
            RefreshAllData();
            MessageBox.Show("Food item updated successfully.", "Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void DeleteFood()
    {
        if (_selectedFoodId == null)
        {
            ShowError("Select a food item from the table first.");
            return;
        }

        DialogResult answer = MessageBox.Show("Are you sure you want to delete this food item?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            _service.DeleteFood(_selectedFoodId.Value);
            ClearFoodFields();
            RefreshAllData();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void ClearFoodFields()
    {
        _selectedFoodId = null;
        _foodNameBox.Clear();
        _foodPriceBox.Value = 1;
        _foodStockBox.Value = 0;
        _menuGrid.ClearSelection();
    }

    private void MenuGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_refreshingMenuGrid || _menuGrid.SelectedRows.Count == 0) return;
        DataGridViewRow selectedRow = _menuGrid.SelectedRows[0];
        if (selectedRow.IsNewRow) return;
        object? idValue = selectedRow.Cells[0].Value;
        if (idValue == null) return;

        int id = Convert.ToInt32(idValue);
        FoodItem? food = _service.GetMenu().FirstOrDefault(item => item.Id == id);
        if (food == null) return;

        _selectedFoodId = food.Id;
        _foodNameBox.Text = food.Name;
        _foodPriceBox.Value = Math.Min(_foodPriceBox.Maximum, Math.Max(_foodPriceBox.Minimum, food.Price));
        _foodStockBox.Value = Math.Min(_foodStockBox.Maximum, Math.Max(_foodStockBox.Minimum, food.Stock));
    }

    private void AddToCart()
    {
        if (_foodCombo.SelectedItem is not FoodItem selectedFood)
        {
            ShowError("Please select a food item.");
            return;
        }

        int quantity = (int)_quantityBox.Value;
        CartItem? existingItem = _cart.FirstOrDefault(item => item.FoodItemId == selectedFood.Id);
        int alreadyInCart = existingItem?.Quantity ?? 0;

        if (alreadyInCart + quantity > selectedFood.Stock)
        {
            ShowError($"Only {selectedFood.Stock} item(s) are currently available.");
            return;
        }

        if (existingItem == null)
        {
            _cart.Add(new CartItem
            {
                FoodItemId = selectedFood.Id,
                FoodName = selectedFood.Name,
                UnitPrice = selectedFood.Price,
                Quantity = quantity
            });
        }
        else
        {
            existingItem.Quantity += quantity;
            existingItem.UnitPrice = selectedFood.Price;
            existingItem.FoodName = selectedFood.Name;
        }

        RefreshCartGrid();
    }

    private void RemoveCartItem()
    {
        if (_cartGrid.CurrentRow == null || _cartGrid.CurrentRow.Index < 0)
        {
            ShowError("Select an item in the cart first.");
            return;
        }

        int rowIndex = _cartGrid.CurrentRow.Index;
        if (rowIndex < _cart.Count) _cart.RemoveAt(rowIndex);
        RefreshCartGrid();
    }

    private void ClearCart()
    {
        _cart.Clear();
        RefreshCartGrid();
    }

    private void PlaceOrder()
    {
        try
        {
            RestaurantOrder order = _service.PlaceOrder(_customerNameBox.Text, _cart);
            string receipt = BuildReceipt(order);
            _cart.Clear();
            _customerNameBox.Clear();
            _quantityBox.Value = 1;
            RefreshAllData();
            ShowReceipt(receipt, order);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            RefreshFoodCombo();
        }
    }

    private string BuildReceipt(RestaurantOrder order)
    {
        System.Text.StringBuilder receipt = new();
        receipt.AppendLine("RESTAURANT MANAGEMENT SYSTEM");
        receipt.AppendLine("----------------------------------------");
        receipt.AppendLine($"Order Number: {order.OrderNumber}");
        receipt.AppendLine($"Customer: {order.CustomerName}");
        receipt.AppendLine($"Date: {order.OrderDate:dd-MMM-yyyy hh:mm tt}");
        receipt.AppendLine("----------------------------------------");
        foreach (CartItem item in order.Items)
            receipt.AppendLine($"{item.FoodName}  x {item.Quantity}  =  Rs. {item.LineTotal:N0}");
        receipt.AppendLine("----------------------------------------");
        receipt.AppendLine($"Subtotal:  Rs. {order.Subtotal:N0}");
        receipt.AppendLine($"Discount:  Rs. {order.Discount:N0}");
        receipt.AppendLine($"FINAL BILL: Rs. {order.FinalTotal:N0}");
        receipt.AppendLine("Thank you for your order!");
        return receipt.ToString();
    }

    private void ShowReceipt(string receipt, RestaurantOrder order)
    {
        Form receiptForm = new()
        {
            Text = $"Receipt - Order #{order.OrderNumber}",
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(480, 560),
            BackColor = Color.White
        };
        TextBox receiptText = new()
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 11),
            Text = receipt,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Padding = new Padding(15)
        };
        Button close = new() { Text = "Close", Dock = DockStyle.Bottom, Height = 42, DialogResult = DialogResult.OK };
        receiptForm.Controls.Add(receiptText);
        receiptForm.Controls.Add(close);
        receiptForm.ShowDialog(this);
    }

    private void RefreshAllData()
    {
        RefreshMenuGrid();
        RefreshFoodCombo();
        RefreshCartGrid();
        RefreshOrdersGrid();
        RefreshHomeSummary();
    }

    private void RefreshMenuGrid()
    {
        if (_menuGrid.Columns.Count == 0) return;
        _refreshingMenuGrid = true;
        _menuGrid.Rows.Clear();
        string searchText = _menuSearchBox.Text.Trim();
        IEnumerable<FoodItem> items = _service.GetMenu();
        if (!string.IsNullOrWhiteSpace(searchText))
            items = items.Where(item => item.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        foreach (FoodItem item in items)
            _menuGrid.Rows.Add(item.Id, item.Name, item.Price.ToString("N0"), item.Stock);
        _menuGrid.ClearSelection();
        _menuGrid.CurrentCell = null;
        _refreshingMenuGrid = false;
    }

    private void RefreshFoodCombo()
    {
        List<FoodItem> menu = _service.GetMenu().Where(item => item.Stock > 0).ToList();
        _foodCombo.DataSource = null;
        _foodCombo.DataSource = menu;
        _foodCombo.DisplayMember = nameof(FoodItem.DisplayText);
        _foodCombo.SelectedIndex = menu.Count > 0 ? 0 : -1;
    }

    private void RefreshCartGrid()
    {
        if (_cartGrid.Columns.Count == 0) return;
        _cartGrid.Rows.Clear();
        foreach (CartItem item in _cart)
            _cartGrid.Rows.Add(item.FoodName, item.Quantity, item.UnitPrice.ToString("N0"), item.LineTotal.ToString("N0"));

        decimal total = _cart.Sum(item => item.LineTotal);
        decimal rate = total >= 5000 ? 15 : total >= 3000 ? 10 : total >= 1500 ? 5 : 0;
        _cartTotalLabel.Text = $"Subtotal: Rs. {total:N0}    Discount: {rate}%";
    }

    private void RefreshOrdersGrid()
    {
        if (_ordersGrid.Columns.Count == 0) return;
        _ordersGrid.Rows.Clear();
        foreach (RestaurantOrder order in _service.GetOrders())
        {
            _ordersGrid.Rows.Add(order.OrderNumber, order.CustomerName,
                order.OrderDate.ToString("dd-MMM-yyyy hh:mm tt"),
                $"Rs. {order.Subtotal:N0}", $"Rs. {order.Discount:N0}", $"Rs. {order.FinalTotal:N0}");
        }
    }

    private void RefreshHomeSummary()
    {
        if (_homeSummaryLabel == null) return;
        List<FoodItem> menu = _service.GetMenu();
        List<RestaurantOrder> orders = _service.GetOrders();
        decimal todaySales = orders.Where(order => order.OrderDate.Date == DateTime.Today).Sum(order => order.FinalTotal);
        _homeSummaryLabel.Text = $"MENU ITEMS     {menu.Count}\nTOTAL ORDERS   {orders.Count}\nTODAY'S SALES  Rs. {todaySales:N0}";
    }

    private Panel CreateFieldPanel(string labelText, Control input, int width)
    {
        Panel panel = new() { Width = width, Height = 75, Margin = new Padding(0, 0, 12, 0) };
        Label label = new() { Text = labelText, AutoSize = true, Location = new Point(0, 3), ForeColor = Color.DimGray };
        input.Location = new Point(0, 27);
        input.Width = width - 5;
        input.Height = 30;
        panel.Controls.Add(label);
        panel.Controls.Add(input);
        return panel;
    }

    private Button CreateActionButton(string text, Color color, Action action)
    {
        Button button = new()
        {
            Text = text,
            Width = 145,
            Height = 38,
            Margin = new Padding(0, 0, 10, 0),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        return button;
    }

    private Label CreatePageTitle(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = _navy
        };
    }

    private DataGridView CreateGrid()
    {
        return new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 38,
            RowTemplate = { Height = 34 },
            Font = new Font("Segoe UI", 9.5F),
            GridColor = Color.FromArgb(230, 234, 239)
        };
    }

    private void ShowError(string message)
    {
        MessageBox.Show(message, "Restaurant Management System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
