using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using abibant_MVVM.Models;

namespace abibant_MVVM.Models.ViewModels
{
    public partial class ContactViewModel : ObservableObject
    {
        private readonly Contact contact;

        public ContactViewModel(Contact contact)
        {
            this.contact = contact;
            // forward property changes from model
            this.contact.PropertyChanged += Contact_PropertyChanged;
            IsEditing = false;
        }

        private void Contact_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // propagate model changes to the view bindings
            if (!string.IsNullOrEmpty(e.PropertyName))
            {
                OnPropertyChanged(e.PropertyName);
            }
        }

        public string Name
        {
            get => contact.Name;
            set 
            { 
                contact.Name = value;
                // Clear error as user types
                if (!string.IsNullOrWhiteSpace(value))
                {
                    NameError = string.Empty;
                }
            }
        }

        public string Email
        {
            get => contact.Email;
            set 
            { 
                contact.Email = value;
                // Clear error as user types
                if (!string.IsNullOrWhiteSpace(value))
                {
                    EmailError = string.Empty;
                }
            }
        }

        public string Phone
        {
            get => contact.Phone;
            set 
            { 
                contact.Phone = value;
                // Clear error as user types
                if (!string.IsNullOrWhiteSpace(value))
                {
                    PhoneError = string.Empty;
                }
            }
        }

        public string Description
        {
            get => contact.Description;
            set => contact.Description = value;
        }

        [ObservableProperty]
        private bool isEditing;

        // Validation error messages
        [ObservableProperty]
        private string nameError = string.Empty;

        [ObservableProperty]
        private string emailError = string.Empty;

        [ObservableProperty]
        private string phoneError = string.Empty;

        [ObservableProperty]
        private bool isFormValid = true;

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
        private void Edit()
        {
            IsEditing = true;
        }

        [RelayCommand]
        private async Task Save()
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

            // Contact properties are already updated via bindings
            IsEditing = false;
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}
