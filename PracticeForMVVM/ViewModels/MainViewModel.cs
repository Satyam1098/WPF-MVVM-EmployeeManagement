using PracticeForMVVM.Commands;
using PracticeForMVVM.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PracticeForMVVM.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<Employee> Employees { get; set; }

        public ICommand LoadEmployeesCommand { get; set; }
        public ICommand AddEmployeeCommand { get; set; }
        public ICommand EditEmployeeCommand { get; set; }

        public MainViewModel()
        {
            Employees = new ObservableCollection<Employee>();

            LoadEmployeesCommand = new LoadEmployeesCommand(this);
            AddEmployeeCommand = new AddEmployeeCommand();
            EditEmployeeCommand = new EditEmployeeCommand();

            LoadEmployeesCommand.Execute(null);
        }
    }
}
