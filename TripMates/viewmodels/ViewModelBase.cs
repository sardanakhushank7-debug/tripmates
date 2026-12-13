
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TripMates.ViewModels
{
    // Base class for all ViewModels.
    // It notifies the UI whenever a property changes.
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
