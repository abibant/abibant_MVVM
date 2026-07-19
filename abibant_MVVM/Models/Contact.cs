using CommunityToolkit.Mvvm.ComponentModel;

namespace abibant_MVVM.Models
{
    // Observable contact model so UI updates when properties change
    public partial class Contact : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phone = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;
    }
}
