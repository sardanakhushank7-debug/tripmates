using TripMates.Views;
using System.Windows;
using TripMates.Data;
using TripMates.Models;
using Microsoft.EntityFrameworkCore;


namespace TripMates
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Load saved trips when the dashboard opens.
            Loaded += async (sender, e) => await LoadTripsAsync();
        }

        // Read all trips and update the dashboard.

        // Loads trips and refreshes all dashboard statistics.
        private async Task LoadTripsAsync()
        {
            try
            {
                using var db = DatabaseHelper.CreateContext();

                // Load trips from the database.
                var trips = await db.Trips
                    .AsNoTracking()
                    .OrderBy(t => t.StartDate)
                    .ToListAsync();

                TripsGrid.ItemsSource = trips;

                // Calculate dashboard statistics.
                int totalTrips = trips.Count;

                int upcomingTrips = trips.Count(t =>
                    t.StartDate.Date >= DateTime.Today);

                int completedTrips = trips.Count(t =>
                    t.EndDate.Date < DateTime.Today);

                decimal totalExpenses =
                    await db.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0;

                // Update the dashboard.
                TotalTripsText.Text = totalTrips.ToString();
                UpcomingTripsText.Text = upcomingTrips.ToString();
                TotalExpensesText.Text = totalExpenses.ToString("C");

                // Update the window title with the application name.
                Title = $"TripMates - {totalTrips} Trips";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard information.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        // Open the form and save a new trip.
        private async void AddTripButton_Click(
            object sender, RoutedEventArgs e)
        {
            AddTripWindow window = new AddTripWindow
            {
                Owner = this
            };

            if (window.ShowDialog() == true &&
                window.ExistingTrip != null)
            {
                try
                {
                    using var db = DatabaseHelper.CreateContext();

                    db.Trips.Add(window.ExistingTrip);

                    await db.SaveChangesAsync();

                    await LoadTripsAsync();

                    MessageBox.Show("Trip added successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving trip: " + ex.Message);
                }
            }
        }

        // Edit the selected trip.
        private async void EditTripButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (TripsGrid.SelectedItem is not Trip selectedTrip)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            AddTripWindow window = new AddTripWindow
            {
                Owner = this
            };

            window.LoadTrip(selectedTrip);

            if (window.ShowDialog() == true &&
                window.ExistingTrip != null)
            {
                try
                {
                    using var db = DatabaseHelper.CreateContext();

                    var trip = await db.Trips
                        .FirstOrDefaultAsync(t => t.Id == selectedTrip.Id);

                    if (trip == null)
                    {
                        MessageBox.Show("Trip not found.");
                        return;
                    }

                    trip.Name = window.ExistingTrip.Name;
                    trip.Destination = window.ExistingTrip.Destination;
                    trip.StartDate = window.ExistingTrip.StartDate;
                    trip.EndDate = window.ExistingTrip.EndDate;
                    trip.Budget = window.ExistingTrip.Budget;

                    await db.SaveChangesAsync();

                    await LoadTripsAsync();

                    MessageBox.Show("Trip updated successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating trip: " + ex.Message);
                }
            }
        }



        // Open the itinerary for the selected trip.
        private void OpenItineraryButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (TripsGrid.SelectedItem is not Trip selectedTrip)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            ActivityWindow window = new ActivityWindow(selectedTrip)
            {
                Owner = this
            };

            window.ShowDialog();
        }

        // Open the expense manager for the selected trip.
        private void OpenExpensesButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (TripsGrid.SelectedItem is not Trip selectedTrip)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            ExpenseWindow window = new ExpenseWindow(selectedTrip)
            {
                Owner = this
            };

            window.ShowDialog();

            // Refresh dashboard totals after closing expenses.
            _ = LoadTripsAsync();
        }

        // Open the weather window using the selected trip's destination.
        private void OpenWeatherButton_Click(object sender, RoutedEventArgs e)
        {
            if (TripsGrid.SelectedItem is not Trip selectedTrip)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            WeatherWindow window = new WeatherWindow(selectedTrip.Destination)
            {
                Owner = this
            };

            window.ShowDialog();
        }

        // Delete the selected trip.
        private async void DeleteTripButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (TripsGrid.SelectedItem is not Trip selectedTrip)
            {
                MessageBox.Show("Please select a trip first.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete '{selectedTrip.Name}'?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using var db = DatabaseHelper.CreateContext();

                var trip = await db.Trips
                    .FirstOrDefaultAsync(t => t.Id == selectedTrip.Id);

                if (trip != null)
                {
                    db.Trips.Remove(trip);

                    await db.SaveChangesAsync();
                }

                await LoadTripsAsync();

                MessageBox.Show("Trip deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting trip: " + ex.Message);
            }
        }
    }
}
