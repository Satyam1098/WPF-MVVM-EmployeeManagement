using PracticeForMVVM.Commands;
using System.Windows;
using System.Windows.Input;

namespace PracticeForMVVM.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; set; }

        public LoginViewModel()
        {
         
            LoginCommand = new LoginCommand(this);
        }
        private void Done(object obj)
        {
            Application.Current.Windows
                .OfType<Window>()
                .SingleOrDefault(w => w.IsActive)
                ?.Close();
        }
    }
}