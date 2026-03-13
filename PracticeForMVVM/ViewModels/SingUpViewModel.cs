using PracticeForMVVM.Models;
using PracticeForMVVM.Commands;
using PracticeForMVVM.Services;
using PracticeForMVVM.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace PracticeForMVVM.ViewModels
{
    public class SignUpViewModel : BaseViewModel
    {
        // Properties for binding
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
        public string PasswordHash { get; set; }

        public ICommand RegisterCommand { get; set; }
        private readonly ApiService _apiService = new ApiService();


        public SignUpViewModel()
        {
            RegisterCommand = new RelayCommand(async _ =>
            {
                var newUser = new User
                {
                    Name = this.Name,
                    Email = this.Email,
                    PhoneNumber = this.PhoneNumber,
                    Address = this.Address,
                    Pincode = this.Pincode,
                    PasswordHash = this.PasswordHash
                };

                var result = await _apiService.Signup(newUser);
                if (result == "User Created" || result == "Success")
                {
                    MessageBox.Show("Registration Successful!");
                }
                else
                {
                    MessageBox.Show("Registration Failed: " + result);
                }
            });
        }
    }
}