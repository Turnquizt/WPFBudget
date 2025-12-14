using System;
using System.Collections.Generic;
using System.Text;

namespace WPFBudget.Models
{
    public class MonthlySummary
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Income { get; set; }
        public decimal Expenses { get; set; }
        public decimal Balance => Income - Expenses;
    }
}
