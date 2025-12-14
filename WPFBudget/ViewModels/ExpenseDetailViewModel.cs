using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Command;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.ViewModels
{
    public class ExpenseDetailViewModel : ViewModelBase
    {
        public readonly IExpenseDataProvider _provider;
        public readonly MainViewModel _main;
        public ExpenseTransaction Expense { get; set; }
        public IEnumerable<ExpenseCategory> Categories { get; } = Enum.GetValues(typeof(ExpenseCategory)) as ExpenseCategory[];
        public IEnumerable<RecurrenceFrequency> Recurring { get; } = Enum.GetValues(typeof(RecurrenceFrequency)) as RecurrenceFrequency[];

        public RecurrenceFrequency SelectedFrequency
        {
            get => Expense.RecurringExpense?.Frequency ?? RecurrenceFrequency.None;
            set
            {
                if (Expense.RecurringExpense == null && value != RecurrenceFrequency.None)
                {
                    Expense.RecurringExpense = new RecurringExpense();
                }

                if (Expense.RecurringExpense != null)
                {
                    Expense.RecurringExpense.Frequency = value;
                }

                RaisePropertyChanged();
            }
        }
        public DelegateCommand SaveExpenseCommand { get; }
        public DelegateCommand DeleteExpenseCommand { get; }
        public DelegateCommand CancelCommand { get; }
        public ExpenseDetailViewModel(ExpenseTransaction expense, MainViewModel main, IExpenseDataProvider provider)
        {
            _provider = provider;
            _main = main;

            Expense = expense;
            _ = LoadExpenseAsync(expense);

            SaveExpenseCommand = new DelegateCommand(async _ => await SaveExpense());
            DeleteExpenseCommand = new DelegateCommand(async _ => await DeleteExpense());
            CancelCommand = new DelegateCommand(_ => Cancel());
        }

        private async Task LoadExpenseAsync(ExpenseTransaction expense)
        {
            var loaded = await _provider.GetExpenseById(expense.Id);
            Expense = loaded ?? expense;
            RaisePropertyChanged(nameof(Expense));
        }
        private async Task SaveExpense()
        {
            if (Expense.Id == 0)
            {
                await _provider.AddExpense(Expense);
            }
            else
            {
                await _provider.UpdateExpense(Expense);
            }
            _main.NavigateToExpenseList();
        }

        private async Task DeleteExpense()
        {
            await _provider.DeleteExpense(Expense);
            _main.NavigateToExpenseList();
        }
        private void Cancel()
        {
            _main.NavigateToExpenseList();
        }
    }
}
