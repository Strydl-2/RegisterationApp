using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using CetContact.Data;
using CetContact.Models;

namespace CetContact.ViewModels;

public partial class ContactViewModel : ObservableObject
{
    private readonly CetContactDatabase _database;

    public ContactViewModel(CetContactDatabase database)
    {
        _database = database;

        try
        {
            PhoneInputs.Add(CreatePhoneInput());
            LoadContacts();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            MainThread.BeginInvokeOnMainThread(async () =>
                await ShowAlertAsync("Database error", "Contacts could not be loaded.")
            );
        }
    }

    // ObservableCollection tells the list on screen when items are added/removed.
    public ObservableCollection<PhoneContact> Contacts { get; } = [];
    public ObservableCollection<PhoneContact> FilteredContacts { get; } = [];
    public ObservableCollection<PhoneNumberInput> PhoneInputs { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    partial void OnSearchTextChanged(string value)
    {
        try
        {
            ApplySearch();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            _ = ShowAlertAsync("Search error", "Contacts could not be searched.");
        }
    }

    // [ObservableProperty] generates the property-changed code for us.
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    public partial PhoneContact? SelectedContact { get; set; }

    public string SaveButtonText => SelectedContact == null ? "Add" : "Update";

    // Runs automatically when SelectedContact changes: copy its values into the form.
    partial void OnSelectedContactChanged(PhoneContact? value)
    {
        try
        {
            Name = value?.Name ?? "";
            Email = value?.Email ?? "";

            PhoneInputs.Clear();

            if (value != null)
            {
                foreach (string number in value.PhoneNumbers)
                {
                    PhoneInputs.Add(CreatePhoneInput(number));
                }
            }

            if (PhoneInputs.Count == 0)
            {
                PhoneInputs.Add(CreatePhoneInput());
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            _ = ShowAlertAsync("Contact error", "The selected contact could not be loaded into the form.");
        }
    }

    private PhoneNumberInput CreatePhoneInput(string number = "")
    {
        try
        {
            return new PhoneNumberInput(RemovePhoneInput)
            {
                Number = number
            };
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("A phone number field could not be created.", ex);
        }
    }

    private void LoadContacts()
    {
        try
        {
            Contacts.Clear();

            foreach (var contact in _database.GetAll())
            {
                Contacts.Add(contact);
            }

            ApplySearch();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact list could not be refreshed.", ex);
        }
    }

    private void ApplySearch()
    {
        try
        {
            string searchText = SearchText.Trim();

            FilteredContacts.Clear();

            foreach (PhoneContact contact in Contacts)
            {
                bool matches = string.IsNullOrWhiteSpace(searchText);

                if (!matches)
                {
                    matches =
                        (contact.Name != null &&
                         contact.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        ||
                        (contact.Email != null &&
                         contact.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase));

                    foreach (string number in contact.PhoneNumbers)
                    {
                        if (number.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        {
                            matches = true;
                            break;
                        }
                    }
                }

                if (matches)
                {
                    FilteredContacts.Add(contact);
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The contact search could not be completed.", ex);
        }
    }

    [RelayCommand]
    private void AddPhone()
    {
        try
        {
            PhoneInputs.Add(CreatePhoneInput());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            _ = ShowAlertAsync("Phone field error", "A new phone number field could not be added.");
        }
    }

    private void RemovePhoneInput(PhoneNumberInput phoneInput)
    {
        try
        {
            PhoneInputs.Remove(phoneInput);

            if (PhoneInputs.Count == 0)
            {
                PhoneInputs.Add(CreatePhoneInput());
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            _ = ShowAlertAsync("Phone field error", "The phone number field could not be removed.");
        }
    }

    private List<string> GetPhoneNumbers()
    {
        try
        {
            List<string> numbers = new List<string>();

            foreach (PhoneNumberInput phone in PhoneInputs)
            {
                if (!string.IsNullOrWhiteSpace(phone.Number))
                {
                    numbers.Add(phone.Number.Trim());
                }
            }

            return numbers;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Phone numbers could not be read.", ex);
        }
    }

    // [RelayCommand] generates a "SaveCommand" property that buttons can bind to.
    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await ShowAlertAsync("Missing name", "Please enter a contact name.");
                return;
            }

            List<string> phoneNumbers = GetPhoneNumbers();

            if (phoneNumbers.Any(number => number.Any(character => character < '0' || character > '9')))
            {
                await ShowAlertAsync("Invalid phone number", "Phone numbers must contain numeric characters only.");
                return;
            }

            string email = Email.Trim();
            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await ShowAlertAsync("Invalid email", "Please enter a valid email address, such as user@domain.com.");
                return;
            }

            PhoneContact contact = new PhoneContact
            {
                Name = Name.Trim(),
                Email = email,
                PhoneNumbers = phoneNumbers
            };

            if (SelectedContact == null)
            {
                _database.AddContact(contact);
            }
            else
            {
                contact.Id = SelectedContact.Id;
                _database.Update(contact);
            }

            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await ShowAlertAsync("Save error", "The contact could not be saved. Please try again.");
        }
    }

    [RelayCommand]
    private async Task Delete()
    {
        try
        {
            if (SelectedContact == null)
            {
                await ShowAlertAsync("No contact selected", "Please select a contact to delete.");
                return;
            }

            _database.Delete(SelectedContact.Id);
            LoadContacts();
            Clear();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await ShowAlertAsync("Delete error", "The contact could not be deleted. Please try again.");
        }
    }

    [RelayCommand]
    private void Clear()
    {
        try
        {
            SelectedContact = null;
            Name = "";
            Email = "";
            PhoneInputs.Clear();
            PhoneInputs.Add(CreatePhoneInput());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            _ = ShowAlertAsync("Form error", "The form could not be cleared.");
        }
    }

    private async Task ShowAlertAsync(string title, string message)
    {
        try
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlert(title, message, "OK");
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }
}
