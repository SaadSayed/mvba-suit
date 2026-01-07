using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Common.Dataload
{

    public class SubjurisdictionTotal
	{
		public string SubjurisdictionKey { get; set; }

		public List<int> YearsDue { get; set; }

		public List<int> CurrentDelinquentYearsDue { get; set; }
		public List<int> CurrentWorkableYearsDue { get; set; }
		public List<int> CurrentWorkableDelinquentYearsDue { get; set; }

		public List<int> NextDelinquentYearsDue { get; set; }
		public List<int> NextWorkableYearsDue { get; set; }
		public List<int> NextWorkableDelinquentYearsDue { get; set; }

		public decimal BaseTax { get; set; }
		public decimal CurrentDelinquentBaseTax { get; set; }
		public decimal CurrentWorkableBaseTax { get; set; }
		public decimal CurrentWorkableDelinquentBaseTax { get; set; }

		public decimal NextDelinquentBaseTax { get; set; }
		public decimal NextWorkableBaseTax { get; set; }
		public decimal NextWorkableDelinquentBaseTax { get; set; }

		public DateTime? CurrentDueDate { get; set; }
		public decimal CurrentTotalDue { get; set; }
		public decimal CurrentDelinquentTotalDue { get; set; }
		public decimal CurrentWorkableTotalDue { get; set; }
		public decimal CurrentWorkableDelinquentTotalDue { get; set; }

		public DateTime? NextDueDate { get; set; }
		public decimal NextTotalDue { get; set; }
		public decimal NextDelinquentTotalDue { get; set; }
		public decimal NextWorkableTotalDue { get; set; }
		public decimal NextWorkableDelinquentTotalDue { get; set; }
		public decimal ThirdTotalDue { get; set; } // not stored
	}
}