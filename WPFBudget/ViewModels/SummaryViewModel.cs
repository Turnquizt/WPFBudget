using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Windows.Input;
using WPFBudget.Command;
using WPFBudget.Helpers;
using WPFBudget.Interfaces;

namespace WPFBudget.ViewModels
{
    public class SummaryViewModel : ViewModelBase
    {
        private readonly SumAlgorithm _sum = new SumAlgorithm();
        private readonly ISummaryDataProvider _provider;

        public ObservableCollection<int> AvailableYears { get; } = new ObservableCollection<int>();
        public ObservableCollection<string> AvailableMonths { get; } = new ObservableCollection<string>();

        public int SelectedYear
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }
        public string SelectedMonth
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }
        public int CalculatedYear
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }

        public string CalculatedMonth
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }
        public string IncomeText
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }
        public string ExpenseText
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }

        public string BalanceText
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }

        public ICommand CalculateSummaryCommand { get; }

        public SummaryViewModel(ISummaryDataProvider provider)
        {
            _provider = provider;

            _ = InitializeAsync();

            CalculateSummaryCommand = new DelegateCommand(async _ => CalculateSummary());
        }

        private async Task InitializeAsync()
        {
            var (incomes, expenses, _) = await _provider.LoadData();

            // För att endast visa år där det finns transaktioner avkommentera nedan.
            /*
            foreach (var year in incomes.Select(i => i.Date.Year).Union(expenses.Select(e => e.Date.Year)).Distinct().OrderBy(y => y))
            {
                AvailableYears.Add(year);
            }
            */

            for (int year = 2025; year <= 2025 + 10; year++)
            {
                AvailableYears.Add(year);
            }

            var sweMonths = new CultureInfo("sv-SE");
            var months = sweMonths.DateTimeFormat.MonthNames.Take(12).ToList();

            foreach (var m in months)
            {
                AvailableMonths.Add(m);
            }

            SelectedMonth = months[DateTime.Now.Month - 1];
            SelectedYear = DateTime.Now.Year;
        }

        private async Task CalculateSummary()
        {
            var (incomes, expenses, recurring) = await _provider.LoadData();

            int monthIndex = AvailableMonths.IndexOf(SelectedMonth) + 1;
            var summary = _sum.GetMonthlySummary(incomes, expenses, recurring, SelectedYear, monthIndex);

            CalculatedYear = SelectedYear;
            CalculatedMonth = SelectedMonth;

            IncomeText = $"Inkomst +{summary.Income:C0}";
            ExpenseText = $"Utgifter -{summary.Expenses:C0}";
            BalanceText = $"Balans {(summary.Balance >= 0 ? "+" : "")}{summary.Balance:C0}";
        }
    }
}
