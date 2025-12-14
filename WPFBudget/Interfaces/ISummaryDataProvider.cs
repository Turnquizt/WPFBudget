using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Models;

namespace WPFBudget.Interfaces
{
    public interface ISummaryDataProvider
    {
        Task<(List<IncomeTransaction> incomes, List<ExpenseTransaction> expenses, List<RecurringExpense> recurring)> LoadData();
    }
}
