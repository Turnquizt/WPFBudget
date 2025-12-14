using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.ViewModels
{
    public class ExpenseListViewModel : ViewModelBase
    {
        private readonly IExpenseDataProvider _provider;

        public ObservableCollection<ExpenseTransaction> ExpenseList { get; set; }
            = new ObservableCollection<ExpenseTransaction>();

        public ExpenseListViewModel(IExpenseDataProvider provider)
        {
            _provider = provider;
            _ = LoadExpenseList();
        }

        private async Task LoadExpenseList()
        {
            ExpenseList.Clear();
            var expenses = await _provider.GetAllExpenses();
            foreach (var expense in expenses)
                ExpenseList.Add(expense);
        }

        public async Task Reload()
        {
            await LoadExpenseList();
        }
    }
}
