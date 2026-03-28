
using CommunityToolkit.Mvvm.ComponentModel;

namespace ContactListApplication.Models.ViewModels;

partial class ContactDetailViewModel : ObservableObject
{
    [ObservableProperty]
    private Contact contact;
}
