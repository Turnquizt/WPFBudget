using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Data;
using WPFBudget.Interfaces;
using WPFBudget.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WPFBudget.DataProviders
{
    public class ExpenseDataProvider : IExpenseDataProvider
    {
        private BudgetDbContext _context;

        public ExpenseDataProvider()
        {
            _context = new BudgetDbContext();
        }

        public async Task AddExpense(ExpenseTransaction expense)
        {
            if (expense.RecurringExpenseId != null)
            {
                var recurringExpense = _context.RecurringExpenses.Find(expense.RecurringExpenseId.Value);
                expense.RecurringExpense = recurringExpense;
            }


            await _context.ExpenseTransactions.AddAsync(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteExpense(ExpenseTransaction expense)
        {
            var existing = await _context.ExpenseTransactions
                                        .Include(e => e.RecurringExpense)
                                        .FirstOrDefaultAsync(e => e.Id == expense.Id);

            if (existing != null)
            {
                _context.ExpenseTransactions.Remove(existing);
                if (existing.RecurringExpense != null)
                {
                    _context.RecurringExpenses.Remove(existing.RecurringExpense);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ExpenseTransaction>> GetAllExpenses()
        {
            return await _context.ExpenseTransactions
                                 .Include(e => e.RecurringExpense)
                                 .AsNoTracking() 
                                 .ToListAsync();
        }

        public async Task<ExpenseTransaction?> GetExpenseById(int id)
        {
            return await _context.ExpenseTransactions
                                 .Include (e => e.RecurringExpense)
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateExpense(ExpenseTransaction updated)
        {
            var existing = await _context.ExpenseTransactions
                .Include(e => e.RecurringExpense)
                .FirstOrDefaultAsync(e => e.Id == updated.Id);

            if (existing == null)
            {
                return;
            }

            existing.Amount = updated.Amount;
            existing.Category = updated.Category;
            existing.Note = updated.Note;
            existing.Date = updated.Date;

            var currentRecurring = existing.RecurringExpense;

            if (updated.RecurringExpense == null || updated.RecurringExpense.Frequency == RecurrenceFrequency.None)
            {
                if (currentRecurring != null)
                {
                    if (currentRecurring.ValidFrom != updated.Date)
                    {
                        currentRecurring.ValidTo = updated.Date;
                    }
                    else
                    {
                        _context.RecurringExpenses.Remove(currentRecurring);
                        existing.RecurringExpense = null;
                        existing.RecurringExpenseId = null;
                    }
                }
            }
            else if (currentRecurring == null)
            {
                var newRecurring = new RecurringExpense
                {
                    Amount = updated.Amount,
                    Category = updated.Category.ToString(),
                    Frequency = updated.RecurringExpense.Frequency,
                    ValidFrom = updated.Date,
                    ValidTo = null
                };

                await _context.RecurringExpenses.AddAsync(newRecurring);
                existing.RecurringExpense = newRecurring;
            }
            else if (currentRecurring.Amount != updated.Amount)
            {
                //Litet "hack" för att inte ha dubbla räkningar på intervall vid ändring av belopp
                currentRecurring.ValidTo = updated.RecurringExpense.Frequency switch
                {
                    RecurrenceFrequency.Månadvis => updated.Date.AddMonths(-1),
                    RecurrenceFrequency.Årligen => updated.Date.AddYears(-1),
                    _ => updated.Date
                };

                currentRecurring.ValidFrom = updated.RecurringExpense.Frequency switch
                {
                    RecurrenceFrequency.Månadvis => currentRecurring.ValidFrom.AddMonths(-1),
                    RecurrenceFrequency.Årligen => currentRecurring.ValidFrom.AddYears(-1),
                    _ => currentRecurring.ValidFrom
                };

                var newRecurring = new RecurringExpense
                {
                    Amount = updated.Amount,
                    Category = updated.Category.ToString(),
                    Frequency = updated.RecurringExpense.Frequency,
                    ValidFrom = updated.RecurringExpense.Frequency switch
                    {
                        RecurrenceFrequency.Månadvis => updated.Date.AddMonths(1),
                        RecurrenceFrequency.Årligen => updated.Date.AddYears(1),
                        _ => updated.Date
                    },
                    ValidTo = null
                };

                await _context.RecurringExpenses.AddAsync(newRecurring);
                existing.RecurringExpense = newRecurring;
            }
            else
            {
                currentRecurring.Category = updated.Category.ToString();
                currentRecurring.Frequency = updated.RecurringExpense.Frequency;
            }

            await _context.SaveChangesAsync();
        }
    }
}
