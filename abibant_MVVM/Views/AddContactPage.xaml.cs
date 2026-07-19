namespace abibant_MVVM.Views;
using abibant_MVVM.Models;
using abibant_MVVM.Models.ViewModels;

public partial class AddContactPage : ContentPage
{
	public AddContactPage()
	{
		InitializeComponent();
		BindingContext = new AddContactViewModel();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
		// Reset form fields every time user navigates to this page
		var viewModel = (AddContactViewModel)BindingContext;
		viewModel.Name = string.Empty;
		viewModel.Email = string.Empty;
		viewModel.Phone = string.Empty;
		viewModel.Description = string.Empty;
	}
}