using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Command;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.ViewModels
{
    public class AddExpenseViewModel : ViewModelBase
    {
        private readonly IExpenseDataProvider _provider;

        public ExpenseCategory SelectedCategory
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
            }
        }

        public IEnumerable<ExpenseCategory> Categories { get; } = Enum.GetValues(typeof(ExpenseCategory)) as ExpenseCategory[];
        public IEnumerable<RecurrenceFrequency> Recurring { get; } = Enum.GetValues(typeof(RecurrenceFrequency)) as RecurrenceFrequency[];
        public ExpenseTransaction NewExpense
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
                AddExpenseCommand.RaiseCanExecuteChanged();
            }
        }

        public DelegateCommand AddExpenseCommand { get; set; }
        public DelegateCommand CloseWindowCommand { get; private set; }

        public AddExpenseViewModel(IExpenseDataProvider provider)
        {
            _provider = provider;

            AddExpenseCommand = new DelegateCommand(async _ => AddExpense());
            CloseWindowCommand = new DelegateCommand(CloseWindow);

            NewExpense = new ExpenseTransaction
            {
                RecurringExpense = new RecurringExpense()
            };
        }

        private async Task AddExpense()
        {
            if (NewExpense.RecurringExpense != null)
            {
                NewExpense.RecurringExpense.Category = NewExpense.Category.ToString();
                NewExpense.RecurringExpense.Amount = NewExpense.Amount;
                NewExpense.RecurringExpense.ValidFrom = NewExpense.RecurringExpense.Frequency switch
                {
                    RecurrenceFrequency.Månadvis => NewExpense.Date.AddMonths(1),
                    RecurrenceFrequency.Årligen => NewExpense.Date.AddYears(1),
                    _ => NewExpense.Date
                };
                if (NewExpense.RecurringExpense.Frequency == RecurrenceFrequency.None)
                {
                    NewExpense.RecurringExpense = null;
                }
            }

            await _provider.AddExpense(NewExpense);

            NewExpense = new ExpenseTransaction
            {
                RecurringExpense = new RecurringExpense()
            };
        }
    }
}
