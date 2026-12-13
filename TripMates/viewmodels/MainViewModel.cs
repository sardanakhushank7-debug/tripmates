
namespace TripMates.ViewModels
{
    // Controls the information displayed on the main dashboard.
    public class MainViewModel : ViewModelBase
    {
        private string _welcomeMessage = "Welcome to TripMates!";

        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set
            {
                _welcomeMessage = value;
                OnPropertyChanged();
            }
        }

        // These values will be connected to the database later.
        public int TotalTrips { get; set; } = 0;

        public int UpcomingTrips { get; set; } = 0;

        public decimal TotalExpenses { get; set; } = 0;
    }
}
