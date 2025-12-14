using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using WPFBudget.Command;
using WPFBudget.Interfaces;
using WPFBudget.Models;
using WPFBudget.Views;

namespace WPFBudget.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ViewModelBase? CurrentView
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged(nameof(CurrentView));
            }
        }
        
        public ICommand OpenAddIncomeCommand { get; }
        public ICommand ShowIncomeViewCommand { get; }
        public ICommand EditIncomeInMainCommand { get; }

        public ICommand OpenAddExpenseCommand { get; }
        public ICommand ShowExpenseViewCommand { get; }
        public ICommand EditExpenseInMainCommand { get; }

        public ICommand ShowSummaryViewCommand { get; }

        public ICommand ExitApplicationCommand { get; }


        private readonly IIncomeDataProvider _incomeProvider;
        private readonly IExpenseDataProvider _expenseProvider;
        private readonly ISummaryDataProvider _summaryProvider;

        public MainViewModel(IIncomeDataProvider incomeProvider, IExpenseDataProvider expenseProvider, ISummaryDataProvider summaryProvider)
        {
            _incomeProvider = incomeProvider;
            _expenseProvider = expenseProvider;
            _summaryProvider = summaryProvider;

            OpenAddIncomeCommand = new DelegateCommand(OpenAddIncome);
            ShowIncomeViewCommand = new DelegateCommand(_ => CurrentView = new IncomeListViewModel(_incomeProvider));
            EditIncomeInMainCommand = new DelegateCommand(EditIncomeInMain);

            OpenAddExpenseCommand = new DelegateCommand(OpenAddExpense);
            ShowExpenseViewCommand = new DelegateCommand(_ => CurrentView = new ExpenseListViewModel(_expenseProvider));
            EditExpenseInMainCommand = new DelegateCommand(EditExpenseInMain);

            ShowSummaryViewCommand = new DelegateCommand(_ => CurrentView = new SummaryViewModel(_summaryProvider));

            ExitApplicationCommand = new DelegateCommand(ExitApplication);
        }

        private void OpenAddIncome(object? parameter)
        {
            var window = new AddIncomeWindow();
            window.ShowDialog();

            if (CurrentView is IncomeListViewModel incomeVM)
            {
                incomeVM.ReloadAsync();
            }
        }
        private void EditIncomeInMain(object? parameter)
        {
            if (parameter is IncomeTransaction income)
            {
                CurrentView = new IncomeDetailViewModel(income, this, _incomeProvider);
            }
        }
        public void NavigateToIncomeList()
        {
            CurrentView = new IncomeListViewModel(_incomeProvider);
        }

        private void OpenAddExpense(object? parameter)
        {
            var window = new AddExpenseWindow();
            window.ShowDialog();

            if (CurrentView is ExpenseListViewModel expenseVM)
            {
                expenseVM.Reload();
            }
        }
        private void EditExpenseInMain(object? parameter)
        {
            if (parameter is ExpenseTransaction expense)
            {
                CurrentView = new ExpenseDetailViewModel(expense, this, _expenseProvider);
            }
        }
        public void NavigateToExpenseList()
        {
            CurrentView = new ExpenseListViewModel(_expenseProvider);
        }

        private void ExitApplication(object? parameter)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}
