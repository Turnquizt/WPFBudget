using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.ViewModels
{
    public class IncomeListViewModel : ViewModelBase
    {
        private readonly IIncomeDataProvider _provider;
        public ObservableCollection<IncomeTransaction> IncomeList { get; set; }
            = new ObservableCollection<IncomeTransaction>();

        public IncomeListViewModel(IIncomeDataProvider provider)
        {
            _provider = provider;
            _ = LoadIncomeListAsync();
        }

        private async Task LoadIncomeListAsync()
        {
            IncomeList.Clear();
            var incomes = await _provider.GetAllIncomes();
            foreach (var income in incomes)
                IncomeList.Add(income);
        }

        public async Task ReloadAsync()
        {
            await LoadIncomeListAsync();
        }
    }
}
