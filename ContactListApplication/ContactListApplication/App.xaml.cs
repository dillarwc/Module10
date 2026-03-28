using ContactListApplication.Views;

namespace ContactListApplication
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new AddContactsPg());
        }
    }
}
