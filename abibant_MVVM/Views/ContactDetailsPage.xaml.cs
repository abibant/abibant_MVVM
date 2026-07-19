namespace abibant_MVVM.Views;
using abibant_MVVM.Models.ViewModels;

public partial class ContactDetailsPage : ContentPage
{
	private Models.Contact current;

	public ContactDetailsPage(Models.Contact contact)
	{
		InitializeComponent();
		current = contact;
		BindingContext = new ContactViewModel(contact);
	}

	private async void BackButton_Clicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}
