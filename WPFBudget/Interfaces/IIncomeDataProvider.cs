using System;
using System.Collections.Generic;
using System.Text;
using WPFBudget.Models;

namespace WPFBudget.Interfaces
{
    public interface IIncomeDataProvider
    {
        Task AddIncome(IncomeTransaction income);
        Task DeleteIncome(IncomeTransaction income);
        Task<IEnumerable<IncomeTransaction>> GetAllIncomes();
        Task<IncomeTransaction> GetIncomeById(int id);
        Task UpdateIncome(IncomeTransaction income);
    }
}
