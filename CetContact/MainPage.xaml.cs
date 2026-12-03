using System.Diagnostics;
using System.Text.RegularExpressions;
using CetContact.ViewModels;

namespace CetContact;

public partial class MainPage : ContentPage
{
    public MainPage(ContactViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnPhoneTextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            if (sender is not Entry entry)
            {
                return;
            }

            string newValue = e.NewTextValue ?? "";
            string numericValue = new string(newValue.Where(character => character >= '0' && character <= '9').ToArray());

            if (!string.Equals(newValue, numericValue, StringComparison.Ordinal))
            {
                entry.Text = numericValue;
                await DisplayAlert("Invalid phone number", "Only numeric characters are allowed in phone number fields.", "OK");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            try
            {
                await DisplayAlert("Input error", "The phone number could not be processed.", "OK");
            }
            catch (Exception alertException)
            {
                Debug.WriteLine(alertException);
            }
        }
    }

    private async void OnEmailUnfocused(object sender, FocusEventArgs e)
    {
        try
        {
            if (sender is not Entry entry)
            {
                return;
            }

            string email = entry.Text?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await DisplayAlert("Invalid email", "Please enter a valid email address, such as user@domain.com.", "OK");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            try
            {
                await DisplayAlert("Input error", "The email address could not be checked.", "OK");
            }
            catch (Exception alertException)
            {
                Debug.WriteLine(alertException);
            }
        }
    }
}
