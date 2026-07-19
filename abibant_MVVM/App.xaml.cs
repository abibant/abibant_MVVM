using abibant_MVVM.Views;
using abibant_MVVM.Models.ViewModels;

namespace abibant_MVVM
{
    public partial class App : Application
    {
        public static ContactsViewModel ContactsVM { get; } = new ContactsViewModel();

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.AddContactPage());
        }

    }
}