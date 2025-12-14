using System;
using System.Collections.Generic;
using System.Text;

namespace WPFBudget.Models
{
    public class RecurringExpense
    {
        public int Id { get; set; }
        public string? Category { get; set; }
        public decimal Amount { get; set; }
        public RecurrenceFrequency Frequency { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }

        public ICollection<ExpenseTransaction> Transactions { get; set; } = new List<ExpenseTransaction>();
    }
    public enum RecurrenceFrequency
    {
        None,
        Månadvis,
        Årligen
    }
}
