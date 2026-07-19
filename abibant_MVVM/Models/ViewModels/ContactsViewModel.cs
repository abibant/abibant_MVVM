using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using abibant_MVVM.Models;

namespace abibant_MVVM.Models.ViewModels
{
    public partial class ContactsViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; } = new ObservableCollection<Contact>();

        public ContactsViewModel()
        {
            // seed with sample data (optional)
            Contacts.Add(new Contact { Name = "Alice Smith", Email = "alice@example.com", Phone = "123-456-7890", Description = "Friend" });
            Contacts.Add(new Contact { Name = "Bob Jones", Email = "bob@example.com", Phone = "987-654-3210", Description = "Colleague" });
        }

        public void AddContact(Contact contact)
        {
            if (contact == null) return;
            Contacts.Add(contact);
        }
    }
}
