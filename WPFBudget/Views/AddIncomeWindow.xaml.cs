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
using WPFBudget.Data;
using WPFBudget.DataProviders;
using WPFBudget.ViewModels;

namespace WPFBudget.Views
{
    /// <summary>
    /// Interaction logic for AddIncomeWindow.xaml
    /// </summary>
    public partial class AddIncomeWindow : Window
    {
        public AddIncomeWindow()
        {
            InitializeComponent();

            var provider = App.ServiceProvider.GetRequiredService<IIncomeDataProvider>();
            DataContext = new AddIncomeViewModel(provider);
        }
    }
}
