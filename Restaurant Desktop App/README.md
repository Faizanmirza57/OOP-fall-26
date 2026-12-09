# Restaurant Management System – Windows Desktop Application

A beginner-friendly C# Windows Forms desktop application based on the original C++ Restaurant Management System.

## Requirements

- Windows 10 or Windows 11
- Visual Studio 2022
- .NET 8 SDK
- In Visual Studio Installer, select the **.NET desktop development** workload

## Run the project

1. Extract `RestaurantDesktopApp.zip`.
2. Open `RestaurantDesktopApp.sln` or `RestaurantDesktopApp.csproj` in Visual Studio 2022.
3. Let Visual Studio restore the project.
4. Press `Ctrl + F5` to run without debugging.

You can also open a terminal in the project folder and run:

```bash
dotnet run
```

## Administrator login

- Username: `admin`
- Password: `1234`

Customer ordering can be opened directly from the Home screen without administrator login.

## Main features

- Administrator login and logout
- Add, update and delete food items
- View menu items, prices and stock
- Customer ordering with a shopping cart
- Stock availability checking and automatic stock deduction
- Automatic discounts: 5% for bills of Rs. 1,500 or more, 10% for Rs. 3,000 or more, and 15% for Rs. 5,000 or more
- Receipt after each confirmed order
- Order history with date, customer and payment totals
- Food names and customer names can contain spaces
- Data is saved automatically in JSON files

## Project layers

- `Models`: FoodItem, CartItem and RestaurantOrder classes
- `Data`: MenuRepository and OrderRepository handle file storage
- `Services`: RestaurantService contains menu, stock, discount and order logic
- `Forms`: MainForm and LoginForm contain the desktop user interface
- `Program.cs`: starts the Windows Forms application

## Data location

The application stores its data in:

`%LOCALAPPDATA%\RestaurantManagementSystem`

The folder contains `menu.json` and `orders.json`. Data remains saved when the application is closed and reopened.

## Note

This is a Windows Forms application and must be run on Windows. The administrator credentials are hard-coded for this academic demonstration project and should be changed before real business use.
