using PracticeForMVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PracticeForMVVM.Views
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
        public MainView()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var row = FindParent<DataGridRow>((CheckBox)sender);
            if (row != null)
                row.Tag = true;
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var row = FindParent<DataGridRow>((CheckBox)sender);
            if (row != null)
                row.Tag = false;
        }

        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null) return null;

            if (parentObject is T parent)
                return parent;
            else
                return FindParent<T>(parentObject);
        }
    }
}
