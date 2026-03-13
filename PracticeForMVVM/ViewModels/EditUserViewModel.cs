using Microsoft.Win32;
using PracticeForMVVM.Commands;
using PracticeForMVVM.Models;
using PracticeForMVVM.Services;
using System.Windows;
using System.Windows.Input;

namespace PracticeForMVVM.ViewModels
{
    public class EditUserViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        public Employee Employee { get; set; }

        public ICommand SaveCommand { get; set; }
        public ICommand DoneCommand { get; set; }
        public ICommand UploadImageCommand { get; set; }

        private bool _isEditMode;

        // ADD MODE
        public EditUserViewModel()
        {
            _apiService = new ApiService();

            Employee = new Employee();
            _isEditMode = false;

            SaveCommand = new RelayCommand(SaveEmployee);
            DoneCommand = new RelayCommand(Done);
            UploadImageCommand = new RelayCommand(UploadImage);
        }

        // EDIT MODE
        public EditUserViewModel(Employee emp)
        {
            _apiService = new ApiService();

            Employee = emp;
            _isEditMode = true;
            SaveCommand = new RelayCommand(SaveEmployee);
            DoneCommand = new RelayCommand(Done);
            UploadImageCommand = new RelayCommand(UploadImage);
        }

        private async void SaveEmployee(object obj)
        {
            if (_isEditMode)
            {
                var result = await _apiService.UpdateEmployee(Employee);

                if (result == "Success")
                    MessageBox.Show("Employee Updated");
                else
                    MessageBox.Show("Update Failed");
            }
            else
            {
                var result = await _apiService.AddEmployee(Employee);

                if (result == "Success")
                    MessageBox.Show("Employee Added");
                else
                    MessageBox.Show("Insert Failed");
            }
        }
        private void UploadImage(object obj)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                Employee.ImagePath = dialog.FileName;

                OnPropertyChanged(nameof(Employee));
            }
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