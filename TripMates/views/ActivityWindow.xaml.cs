
using System.Globalization;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using TripMates.Data;
using TripMates.Models;

namespace TripMates.Views
{
    public partial class ActivityWindow : Window
    {
        private readonly int _tripId;
        private readonly Trip _trip;

        public ActivityWindow(Trip trip)
        {
            InitializeComponent();

            _tripId = trip.Id;
            _trip = trip;

            TripNameText.Text =
                $"{trip.Name} - {trip.Destination}";

            ActivityDatePicker.SelectedDate = trip.StartDate;

            Loaded += async (s, e) => await LoadActivitiesAsync();
        }

        // Display all activities belonging to this trip.
        private async Task LoadActivitiesAsync()
        {
            using var db = DatabaseHelper.CreateContext();

            var activities = await db.Activities
                .AsNoTracking()
                .Where(a => a.TripId == _tripId)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.StartTime)
                .ToListAsync();

            ActivitiesGrid.ItemsSource = activities;
        }

        // Add a new activity and check for overlapping schedules.
        private async void AddActivityButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ActivityNameBox.Text))
            {
                MessageBox.Show("Please enter an activity name.");
                return;
            }

            if (ActivityDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select an activity date.");
                return;
            }

            DateTime activityDate =
                ActivityDatePicker.SelectedDate.Value.Date;

            if (activityDate < _trip.StartDate.Date ||
                activityDate > _trip.EndDate.Date)
            {
                MessageBox.Show("Activity date must be within the trip dates.");
                return;
            }

            // Validate time format.
            if (!TimeSpan.TryParseExact(
                    StartTimeBox.Text,
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan startTime) ||
                !TimeSpan.TryParseExact(
                    EndTimeBox.Text,
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan endTime))
            {
                MessageBox.Show("Enter time using HH:mm format.");
                return;
            }

            if (startTime >= endTime)
            {
                MessageBox.Show("End time must be after start time.");
                return;
            }

            if (!decimal.TryParse(ActivityCostBox.Text, out decimal cost) ||
                cost < 0)
            {
                MessageBox.Show("Enter a valid non-negative cost.");
                return;
            }

            try
            {
                using var db = DatabaseHelper.CreateContext();

                // Check whether the new activity overlaps an existing one.
                bool conflict = await db.Activities.AnyAsync(a =>
                    a.TripId == _tripId &&
                    a.Date.Date == activityDate &&
                    startTime < a.EndTime &&
                    endTime > a.StartTime);

                if (conflict)
                {
                    MessageBoxResult answer = MessageBox.Show(
                        "This activity overlaps with another scheduled activity. Do you want to continue?",
                        "Schedule Conflict",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (answer != MessageBoxResult.Yes)
                        return;
                }

                Activity activity = new Activity
                {
                    Name = ActivityNameBox.Text.Trim(),
                    Description = DescriptionBox.Text.Trim(),
                    Date = activityDate,
                    StartTime = startTime,
                    EndTime = endTime,
                    EstimatedCost = cost,
                    TripId = _tripId
                };

                db.Activities.Add(activity);

                await db.SaveChangesAsync();

                await LoadActivitiesAsync();

                ActivityNameBox.Clear();
                DescriptionBox.Clear();
                ActivityCostBox.Clear();

                MessageBox.Show("Activity added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding activity: " + ex.Message);
            }
        }

        // Delete a selected activity.
        private async void DeleteActivityButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (ActivitiesGrid.SelectedItem is not Activity selected)
            {
                MessageBox.Show("Please select an activity first.");
                return;
            }

            if (MessageBox.Show(
                "Delete this activity?",
                "Confirm Delete",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            using var db = DatabaseHelper.CreateContext();

            var activity = await db.Activities
                .FirstOrDefaultAsync(a => a.Id == selected.Id);

            if (activity != null)
            {
                db.Activities.Remove(activity);
                await db.SaveChangesAsync();
            }

            await LoadActivitiesAsync();
        }
    }
}
