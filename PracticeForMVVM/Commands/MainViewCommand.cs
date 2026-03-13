using PracticeForMVVM.Models;
using PracticeForMVVM.Services;
using PracticeForMVVM.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PracticeForMVVM.Commands
{
    public class MainViewCommand : ICommand
    {
        private readonly MainViewModel _viewModel;
        private readonly ApiService _apiService;

        public MainViewCommand(MainViewModel viewModel)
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
            var result = await _apiService.GetEmployee();

            if (result != null)
            {
                _viewModel.Employees.Clear();

                foreach (var emp in result)
                {
                    _viewModel.Employees.Add(emp);
                }
            }
        }

    }
}