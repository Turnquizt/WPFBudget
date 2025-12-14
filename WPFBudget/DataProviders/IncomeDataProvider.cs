using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Interfaces;
using WPFBudget.Models;
using WPFBudget.Data;
using Microsoft.EntityFrameworkCore;

namespace WPFBudget.DataProviders
{
    public class IncomeDataProvider : IIncomeDataProvider
    {
        private BudgetDbContext _context;

        public IncomeDataProvider()
        {
            _context = new BudgetDbContext();
        }

        public async Task AddIncome(IncomeTransaction income)
        {
            await _context.IncomeTransactions.AddAsync(income);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteIncome(IncomeTransaction income)
        {
            _context.IncomeTransactions.Remove(income);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<IncomeTransaction>> GetAllIncomes()
        {
            
            return await _context.IncomeTransactions
                                .AsNoTracking()
                                .ToListAsync();
        }

        public async Task<IncomeTransaction> GetIncomeById(int id)
        {
            return await _context.IncomeTransactions
                                .AsNoTracking()
                                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task UpdateIncome(IncomeTransaction income)
        {
            var existing = await _context.IncomeTransactions.FindAsync(income.Id);

            if(existing != null)
            {
                existing.Amount = income.Amount;
                existing.Category = income.Category;
                existing.Note = income.Note;
                existing.Date = income.Date;

                await _context.SaveChangesAsync();
            }
        }
    }
}
