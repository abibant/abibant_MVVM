using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using abibant_MVVM.Models;
using abibant_MVVM.Views;

namespace abibant_MVVM.Models.ViewModels
{
    public partial class AddContactViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string phone = string.Empty;

        [ObservableProperty]
        private string description = string.Empty;

        // Validation error messages
        [ObservableProperty]
        private string nameError = string.Empty;

        [ObservableProperty]
        private string emailError = string.Empty;

        [ObservableProperty]
        private string phoneError = string.Empty;

        [ObservableProperty]
        private bool isFormValid = true;

        // Clear errors as user types
        partial void OnNameChanged(string value)
        {
            // Only clear error if user is fixing it, don't validate yet
            if (!string.IsNullOrWhiteSpace(value))
            {
                NameError = string.Empty;
            }
        }

        partial void OnEmailChanged(string value)
        {
            // Only clear error if user is fixing it, don't validate yet
            if (!string.IsNullOrWhiteSpace(value))
            {
                EmailError = string.Empty;
            }
        }

        partial void OnPhoneChanged(string value)
        {
            // Only clear error if user is fixing it, don't validate yet
            if (!string.IsNullOrWhiteSpace(value))
            {
                PhoneError = string.Empty;
            }
        }

        private void ValidateName()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                NameError = "Please enter a name";
            }
            else
            {
                NameError = string.Empty;
            }
        }

        private void ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                EmailError = "Please enter an email";
            }
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                EmailError = "Please enter a valid email";
            }
            else
            {
                EmailError = string.Empty;
            }
        }

        private void ValidatePhone()
        {
            if (string.IsNullOrWhiteSpace(Phone))
            {
                PhoneError = string.Empty;
                return;
            }

            // Strip all non-numeric characters
            string digitsOnly = Regex.Replace(Phone, @"[^\d]", "");

            // Check if it's exactly 10 digits (US phone)
            if (digitsOnly.Length != 10)
            {
                PhoneError = "Phone must be 10 digits (e.g., 123-456-7890)";
            }
            else
            {
                PhoneError = string.Empty;
            }
        }

        private void UpdateFormValidity()
        {
            IsFormValid = string.IsNullOrEmpty(NameError) &&
                         string.IsNullOrEmpty(EmailError) &&
                         string.IsNullOrEmpty(PhoneError) &&
                         !string.IsNullOrWhiteSpace(Name) &&
                         !string.IsNullOrWhiteSpace(Email);
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            // Validate only when user submits
            ValidateName();
            ValidateEmail();
            ValidatePhone();
            UpdateFormValidity();

            if (!IsFormValid)
            {
                // Errors are already displayed on the form as red text
                // No need for a dialog - user can see what's wrong
                return;
            }

            var contact = new Contact
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                Description = Description
            };

            // Add to shared contacts collection
            App.ContactsVM.AddContact(contact);

            // Navigate to contacts page
            await Application.Current.MainPage.Navigation.PushAsync(new ContactPage());
        }
    }
}
