
using System.Windows;
using TripMates.Models;

namespace TripMates.Views
{
    public partial class AddTripWindow : Window
    {
        // Holds the trip being edited, or null for a new trip.
        public Trip? ExistingTrip { get; set; }

        public AddTripWindow()
        {
            InitializeComponent();

            StartDatePicker.SelectedDate = DateTime.Today;
            EndDatePicker.SelectedDate = DateTime.Today.AddDays(3);
        }

        // Load existing trip information into the form.
        public void LoadTrip(Trip trip)
        {
            ExistingTrip = trip;

            NameBox.Text = trip.Name;
            DestinationBox.Text = trip.Destination;
            StartDatePicker.SelectedDate = trip.StartDate;
            EndDatePicker.SelectedDate = trip.EndDate;
            BudgetBox.Text = trip.Budget.ToString("0.00");
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate the required information.
            if (string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(DestinationBox.Text))
            {
                MessageBox.Show("Please enter the trip name and destination.");
                return;
            }

            if (StartDatePicker.SelectedDate == null ||
                EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both trip dates.");
                return;
            }

            if (EndDatePicker.SelectedDate < StartDatePicker.SelectedDate)
            {
                MessageBox.Show("End date cannot be before start date.");
                return;
            }

            // Validate the budget.
            if (!decimal.TryParse(BudgetBox.Text, out decimal budget) ||
                budget < 0)
            {
                MessageBox.Show("Please enter a valid non-negative budget.");
                return;
            }

            // Validate the trip dates.
            if (EndDatePicker.SelectedDate.Value.Date <
                StartDatePicker.SelectedDate.Value.Date)
            {
                MessageBox.Show("The end date cannot be before the start date.");
                return;
            }

            // Return the entered information to the main window.
            Trip result = ExistingTrip ?? new Trip();

            result.Name = NameBox.Text.Trim();
            result.Destination = DestinationBox.Text.Trim();
            result.StartDate = StartDatePicker.SelectedDate.Value;
            result.EndDate = EndDatePicker.SelectedDate.Value;
            result.Budget = budget;

            ExistingTrip = result;

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
