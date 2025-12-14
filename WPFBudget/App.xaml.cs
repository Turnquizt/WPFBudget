using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using WPFBudget.DataProviders;
using WPFBudget.Interfaces;
using WPFBudget.ViewModels;

namespace WPFBudget
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddScoped<IIncomeDataProvider, IncomeDataProvider>();
            services.AddScoped<IExpenseDataProvider, ExpenseDataProvider>();
            services.AddScoped<ISummaryDataProvider, SummaryDataProvider>();

            ServiceProvider = services.BuildServiceProvider();

            var mainWindow = new MainWindow
            {
                DataContext = new MainViewModel(
                    ServiceProvider.GetRequiredService<IIncomeDataProvider>(),
                    ServiceProvider.GetRequiredService<IExpenseDataProvider>(),
                    ServiceProvider.GetRequiredService<ISummaryDataProvider>())
            };
            mainWindow.Show();
        }
    }

}
