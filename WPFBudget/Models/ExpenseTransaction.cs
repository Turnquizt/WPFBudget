using System;
using System.Collections.Generic;
using System.Text;

namespace WPFBudget.Models
{
    public class ExpenseTransaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public int? RecurringExpenseId { get; set; }
        public RecurringExpense? RecurringExpense { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public ExpenseCategory Category { get; set; }
        public string? Note { get; set; }
    }
}
