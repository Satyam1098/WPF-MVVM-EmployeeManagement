using PracticeForMVVM.ViewModels;
using PracticeForMVVM.Views;
using System;
using System.Windows.Input;

namespace PracticeForMVVM.Commands
{
    public class AddEmployeeCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            var view = new EditView();
            view.DataContext = new EditUserViewModel(); 
            view.ShowDialog();
        }
    }
}