using PracticeForMVVM.Models;
using PracticeForMVVM.Services;
using PracticeForMVVM.ViewModels;
using PracticeForMVVM.Views;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PracticeForMVVM.Commands
{
    public class LoginCommand : ICommand
    {
        private readonly LoginViewModel _viewModel;
        private readonly ApiService _apiService;

        public LoginCommand(LoginViewModel viewModel)
        {
            _viewModel = viewModel;
            _apiService = new ApiService();
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true; 
        }

        public async void Execute(object? parameter)
        {
            if (parameter is PasswordBox passwordBox)
            {
                string password = passwordBox.Password;

                var loginUser = new LoginUser
                {
                    Username = _viewModel.Username,
                    PasswordHash = password
                };

                var result = await _apiService.Login(loginUser);
                if (result == "Success")
                {
                    //MessageBox.Show("Login Success");
                    var main = new MainView();
                    main.Show();
                    Application.Current.Windows[0].Close();
                }
                else
                {
                    MessageBox.Show("Login Failed");
                }
            }
        }
    }
}