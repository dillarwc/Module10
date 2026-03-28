using ContactListApplication.Models.ViewModels;
using ContactListApplication.Models;

namespace ContactListApplication.Views;

public partial class ContactsPg : ContentPage
{
    public ContactsPg()
    {
        InitializeComponent();
    }

    private void Lv_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        var contact = e.Item as Models.Contact;
        var contactViewModel = new ContactDetailViewModel { Contact = contact };
        var contactDetail = new ContactDetailsPg();
        contactDetail.BindingContext = contactViewModel;
        Navigation.PushAsync(contactDetail);

    }
}