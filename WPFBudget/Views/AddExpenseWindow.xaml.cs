using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WPFBudget.Interfaces;
using WPFBudget.ViewModels;

namespace WPFBudget.Views
{
    /// <summary>
    /// Interaction logic for AddExpenseWindow.xaml
    /// </summary>
    public partial class AddExpenseWindow : Window
    {
        public AddExpenseWindow()
        {
            InitializeComponent();
            var provider = App.ServiceProvider.GetRequiredService<IExpenseDataProvider>();
            DataContext = new AddExpenseViewModel(provider);
        }
    }
}
