using PracticeForMVVM.Models;
using PracticeForMVVM.ViewModels;
using PracticeForMVVM.Views;
using System;
using System.Windows.Input;

namespace PracticeForMVVM.Commands
{
    public class EditEmployeeCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            var emp = parameter as Employee;

            var view = new EditView();
            view.DataContext = new EditUserViewModel(emp);
            view.ShowDialog();
        }
    }
}