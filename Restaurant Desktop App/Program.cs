using RestaurantDesktopApp.Forms;

namespace RestaurantDesktopApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
