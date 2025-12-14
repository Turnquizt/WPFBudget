using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WPFBudget.Data;
using WPFBudget.Interfaces;
using WPFBudget.Models;

namespace WPFBudget.DataProviders
{
    public class SummaryDataProvider : ISummaryDataProvider
    {
        private BudgetDbContext _context;

        public SummaryDataProvider()
        {
            _context = new BudgetDbContext();
            
        }
        public async Task<(List<IncomeTransaction> incomes, List<ExpenseTransaction> expenses, List<RecurringExpense> recurring)> LoadData()
        {
            var incomes = await _context.IncomeTransactions.ToListAsync();
            var expenses = await _context.ExpenseTransactions.ToListAsync();
            var recurring = await _context.RecurringExpenses.ToListAsync();
            return (incomes, expenses, recurring);
        }
    }
}
