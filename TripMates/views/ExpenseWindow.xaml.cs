
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TripMates.Data;
using TripMates.Models;

namespace TripMates.Views
{
    public partial class ExpenseWindow : Window
    {
        private readonly int _tripId;
        private readonly Trip _trip;

        public ExpenseWindow(Trip trip)
        {
            InitializeComponent();

            _tripId = trip.Id;
            _trip = trip;

            TripNameText.Text = trip.Name + " - " + trip.Destination;

            CategoryBox.SelectedIndex = 0;

            Loaded += async (s, e) => await LoadExpensesAsync();
        }

        // Load expenses and update the budget summary.
        private async Task LoadExpensesAsync()
        {
            using var db = DatabaseHelper.CreateContext();

            var expenses = await db.Expenses
                .AsNoTracking()
                .Where(e => e.TripId == _tripId)
                .OrderByDescending(e => e.Date)
                .ToListAsync();

            ExpensesGrid.ItemsSource = expenses;

            decimal spent = expenses.Sum(e => e.Amount);
            decimal remaining = _trip.Budget - spent;

            BudgetText.Text = _trip.Budget.ToString("C");
            SpentText.Text = spent.ToString("C");
            RemainingText.Text = remaining.ToString("C");

            // Change the remaining budget color if it goes below zero.
            RemainingText.Foreground = remaining < 0
                ? System.Windows.Media.Brushes.Red
                : System.Windows.Media.Brushes.DarkGreen;
        }

        // Save a new expense.
        private async void AddExpenseButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (CategoryBox.SelectedItem is not ComboBoxItem category)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            // Validate that the expense amount is a positive number.

            if (!decimal.TryParse(AmountBox.Text, out decimal amount) ||
                amount <= 0)
            {
                MessageBox.Show("Enter a valid amount greater than zero.");
                return;
            }

            try
            {
                using var db = DatabaseHelper.CreateContext();

                Expense expense = new Expense
                {
                    Category = category.Content.ToString()!,
                    Description = DescriptionBox.Text.Trim(),
                    Amount = amount,
                    Date = DateTime.Now,
                    TripId = _tripId
                };

                db.Expenses.Add(expense);

                await db.SaveChangesAsync();

                AmountBox.Clear();
                DescriptionBox.Clear();

                await LoadExpensesAsync();

                MessageBox.Show("Expense saved successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving expense: " + ex.Message);
            }
        }

        // Delete an expense.
        private async void DeleteExpenseButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (ExpensesGrid.SelectedItem is not Expense selected)
            {
                MessageBox.Show("Please select an expense first.");
                return;
            }

            if (MessageBox.Show(
                "Delete this expense?",
                "Confirm Delete",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            using var db = DatabaseHelper.CreateContext();

            var expense = await db.Expenses
                .FirstOrDefaultAsync(e => e.Id == selected.Id);

            if (expense != null)
            {
                db.Expenses.Remove(expense);
                await db.SaveChangesAsync();
            }

            await LoadExpensesAsync();
        }
    }
}
