namespace abibant_MVVM.Views;

public partial class ContactPage : ContentPage
{
	public ContactPage()
	{
		InitializeComponent();
		BindingContext = App.ContactsVM;
	}

	private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection == null || e.CurrentSelection.Count == 0) return;
		var contact = e.CurrentSelection[0] as Models.Contact;
		if (contact == null) return;

		await Navigation.PushAsync(new ContactDetailsPage(contact));
		// clear selection
		((CollectionView)sender).SelectedItem = null;
	}

	private async void Contact_Tapped(object sender, TappedEventArgs e)
	{
		var contact = e.Parameter as Models.Contact;
		if (contact != null)
		{
			await Navigation.PushAsync(new ContactDetailsPage(contact));
		}
	}

	private async void AddContactButton_Clicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new AddContactPage());
	}
}