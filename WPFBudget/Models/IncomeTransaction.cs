using System;
using System.Collections.Generic;
using System.Text;

namespace WPFBudget.Models
{
    public class IncomeTransaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public IncomeCategory Category { get; set; }
        public string? Note { get; set; }
    }
}
