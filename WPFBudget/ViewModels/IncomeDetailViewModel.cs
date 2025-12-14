using WPFBudget.Command;
using WPFBudget.Data;
using WPFBudget.DataProviders;
using WPFBudget.Interfaces;
using WPFBudget.Models;
using WPFBudget.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace WPFBudget.ViewModels
{
    public class IncomeDetailViewModel : ViewModelBase
    {
        private readonly IIncomeDataProvider _provider;
        private readonly MainViewModel _main;

        public IncomeTransaction Income {  get; set; }

        public ICommand SaveIncomeCommand { get; }
        public ICommand DeleteIncomeCommand { get; }
        public ICommand CancelCommand { get; }

        public IEnumerable<IncomeCategory> Categories { get; } = Enum.GetValues(typeof(IncomeCategory)) as IncomeCategory[];

        public IncomeDetailViewModel(IncomeTransaction income, MainViewModel main, IIncomeDataProvider provider)
        {
            _provider = provider;
            _main = main;

            Income  = income;
            _ = LoadDataAsync(income);

            SaveIncomeCommand = new DelegateCommand(_ => SaveIncome());
            DeleteIncomeCommand = new DelegateCommand(_ => DeleteIncome());
            CancelCommand = new DelegateCommand(_ => Cancel());
        }

        private async Task LoadDataAsync(IncomeTransaction income)
        {
            var loaded = await _provider.GetIncomeById(income.Id);
            Income = loaded ?? income;
            RaisePropertyChanged(nameof(Income));
        }
        private async Task SaveIncome()
        {
            if (Income.Id == 0)
            {
                await _provider.AddIncome(Income);
            }
            else
            {
                await _provider.UpdateIncome(Income);
            }

            _main.NavigateToIncomeList();
        }

        private async Task DeleteIncome()
        {
            if (Income.Id != 0)
            {
                await _provider.DeleteIncome(Income);
            }
            _main.NavigateToIncomeList();
        }

        private void Cancel()
        {
            _main.NavigateToIncomeList();
        }
    }
}
