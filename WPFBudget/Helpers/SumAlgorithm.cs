using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Data;
using WPFBudget.Models;

namespace WPFBudget.Helpers
{
    public class SumAlgorithm
    {
        private readonly BudgetDbContext _context;

        public SumAlgorithm()
        {
            _context = new BudgetDbContext();
        }
        private int annualWorkHours = 2080; // 40 timmar * 52 veckor

        public decimal GetMonthlySalary(decimal annualIncome)
        {
            var hourlyRate = annualIncome / annualWorkHours;
            var monthlyHours = annualWorkHours / 12;
            return hourlyRate * monthlyHours;
        }
        public decimal GetAnnualIncomePerMonth(IEnumerable<IncomeTransaction> incomes, int year)
        {
            var annualSalary = GetAnnualIncome(year);
            var monthlyFromAnnual = annualSalary / 12;
            return monthlyFromAnnual;
        }

        public decimal GetAnnualIncome(int year)
        {
            return _context.IncomeTransactions.Where(i => i.Date.Year == year && i.Category == IncomeCategory.Årsinkomst)
                .Select(i => i.Amount)
                .FirstOrDefault();
        }
        public decimal GetMonthlyIncomeExceptForSalary(IEnumerable<IncomeTransaction> incomes, int year, int month)
        {
            return incomes
                .Where(i => i.Date.Year == year && i.Date.Month == month && i.Category != IncomeCategory.Årsinkomst)
                .Sum(i => i.Amount);
        }
        public decimal GetMonthlyExpenses(IEnumerable<ExpenseTransaction> expenses, int year, int month)
        {
            return expenses
                .Where(e => e.Date.Year == year && e.Date.Month == month)
                .Sum(e => e.Amount);
        }
        public decimal GetMonthlyBalance(IEnumerable<IncomeTransaction> incomes, IEnumerable<ExpenseTransaction> expenses, int year, int month)
        {
            var totalIncome = GetMonthlyIncomeExceptForSalary(incomes, year, month) + GetAnnualIncomePerMonth(incomes, year);
            var totalExpenses = GetMonthlyExpenses(expenses, year, month);
            return totalIncome - totalExpenses;
        }
        public decimal GetMonthlyExpenseForecast(IEnumerable<RecurringExpense> recurringExpenses, int year, int month)
        {
            return recurringExpenses
                .Sum(e => e.Amount * GetOccurrencesInMonth(e, year, month));
        }
        public static int GetOccurrencesInMonth(RecurringExpense expense, int year, int month)
        {
            var targetStart = new DateTime(year, month, 1);
            var targetEnd = targetStart.AddMonths(1).AddDays(-1);

            if (expense.ValidTo.HasValue && expense.ValidTo.Value <= targetStart)
            {
                return 0;
            }
            if (expense.ValidFrom > targetEnd)
            {
                return 0;
            }

            switch (expense.Frequency)
            {
                case RecurrenceFrequency.None:
                    return (expense.ValidFrom.Year == year && expense.ValidFrom.Month == month) ? 1 : 0;

                case RecurrenceFrequency.Månadvis:
                    return expense.ValidFrom <= targetEnd ? 1 : 0;

                case RecurrenceFrequency.Årligen:
                    return (expense.ValidFrom.Month == month &&
                            expense.ValidFrom.Day <= DateTime.DaysInMonth(year, month) &&
                            expense.ValidFrom <= targetEnd) ? 1 : 0;

                default:
                    return 0;
            }
        }
        public MonthlySummary GetMonthlySummary(
            IEnumerable<IncomeTransaction> incomes,
            IEnumerable<ExpenseTransaction> expenses,
            IEnumerable<RecurringExpense> recurringExpenses,
            int year, int month)
        {
            var incomeNoSalary = GetMonthlyIncomeExceptForSalary(incomes, year, month);
            var annualPerMonthIncome = GetAnnualIncomePerMonth(incomes, year);

            var incomeTotal = incomeNoSalary + annualPerMonthIncome;

            var expenseTotal = GetMonthlyExpenses(expenses, year, month)
                             + GetMonthlyExpenseForecast(recurringExpenses, year, month);

            return new MonthlySummary
            {
                Year = year,
                Month = month,
                Income = incomeTotal,
                Expenses = expenseTotal
            };

        }
    }
}
