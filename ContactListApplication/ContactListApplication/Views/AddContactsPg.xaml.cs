using ContactListApplication.Models.ViewModels;

namespace ContactListApplication.Views;

public partial class AddContactsPg : ContentPage
{
    private ContactListViewModel contactListViewModel;
    public AddContactsPg()
    {
        InitializeComponent();
        contactListViewModel = new ContactListViewModel();
        BindingContext = contactListViewModel;


    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        var contactList = new ContactsPg();
        contactList.BindingContext = contactListViewModel;
        Navigation.PushAsync(contactList);
    }
}