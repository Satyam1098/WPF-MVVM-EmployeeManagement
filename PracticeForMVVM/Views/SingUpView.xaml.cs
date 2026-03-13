using System.Windows;
using PracticeForMVVM.Views;

namespace PracticeForMVVM.Views
{
    public partial class SingUpView : Window
    {
        public SingUpView()
        {
            InitializeComponent();
        }

        private void LoginNow_Click(object sender, RoutedEventArgs e)
        {
            LoginView login = new LoginView();
            login.Show();

            this.Close(); 
        }
    }
}