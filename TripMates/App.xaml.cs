
using System.Windows;
using TripMates.Data;

namespace TripMates
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Initialize the SQLite database before opening the dashboard.
                await DatabaseInitializer.InitializeAsync();

                // Open the main application window.
                MainWindow window = new MainWindow();
                window.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to initialize the database:\n" + ex.Message,
                    "TripMates Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }
    }
}
