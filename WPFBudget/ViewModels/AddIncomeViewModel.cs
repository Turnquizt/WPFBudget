using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using WPFBudget.Command;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.ViewModels
{
    public class AddIncomeViewModel : ViewModelBase
    {
        private readonly IIncomeDataProvider _provider;

        public IncomeCategory SelectedCategory
        {
            get => field;
            set
            {
                field = value;
                NewIncome.Category = value;

                SetDateForNewIncome();

                RaisePropertyChanged();
                RaisePropertyChanged(nameof(IsYearMode));
                RaisePropertyChanged(nameof(IsDateEnabled));
                RaisePropertyChanged(nameof(NewIncome));
            }
        }

        public IEnumerable<IncomeCategory> Categories { get; } = Enum.GetValues(typeof(IncomeCategory)) as IncomeCategory[];

        public IncomeTransaction NewIncome
        {
            get => field;
            set
            {
                field = value;
                RaisePropertyChanged();
                AddIncomeCommand.RaiseCanExecuteChanged();
            }
        }

        public IEnumerable<int> Years { get; } = Enumerable.Range(DateTime.Now.Year, 10);
        public bool IsDateEnabled => NewIncome.Category != IncomeCategory.Årsinkomst;
        public bool IsYearMode => NewIncome.Category == IncomeCategory.Årsinkomst;

        public int SelectedYear
        {
            get => field;
            set
            {
                field = value;
                SetDateForNewIncome();
                RaisePropertyChanged(nameof(SelectedYear));
            }
        } = DateTime.Now.Year;

        public DelegateCommand AddIncomeCommand { get; set; }
        public DelegateCommand CloseWindowCommand { get; private set; }
        
        public AddIncomeViewModel(IIncomeDataProvider provider)
        {
            _provider = provider;

            AddIncomeCommand = new DelegateCommand(async _ => await AddIncome());
            CloseWindowCommand = new DelegateCommand(CloseWindow);

            NewIncome = new IncomeTransaction();
            SetDateForNewIncome();
        }

        private void SetDateForNewIncome()
        {
            if (NewIncome.Category == IncomeCategory.Årsinkomst)
            {
                NewIncome.Date = new DateTime(SelectedYear, 1, 1);
            }
        }

        private bool IncomeNotNullOrEmpty()
        {
            return NewIncome != null && NewIncome.Amount > 0;
        }

        private async Task AddIncome()
        {
            await _provider.AddIncome(NewIncome);

            NewIncome = new IncomeTransaction();
            SetDateForNewIncome();
        }
    }
}
