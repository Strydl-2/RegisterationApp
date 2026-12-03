using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CetContact.ViewModels;

public class PhoneNumberInput : ObservableObject
{
    private string _number = "";

    public string Number
    {
        get => _number;
        set
        {
            try
            {
                SetProperty(ref _number, value);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }

    public IRelayCommand RemoveCommand { get; }

    public PhoneNumberInput(Action<PhoneNumberInput> removeAction)
    {
        try
        {
            RemoveCommand = new RelayCommand(() => removeAction(this));
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The phone input could not be initialized.", ex);
        }
    }
}
