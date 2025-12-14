using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Models;

namespace WPFBudget.Interfaces
{
    public interface IExpenseDataProvider
    {
        Task AddExpense(ExpenseTransaction expense);
        Task<ExpenseTransaction?> GetExpenseById(int id);
        Task<IEnumerable<ExpenseTransaction>> GetAllExpenses();
        Task UpdateExpense(ExpenseTransaction expense);
        Task DeleteExpense(ExpenseTransaction expense);
    }
}
