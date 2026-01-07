using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TitleResearchFeeSummaryModelForTemplates
	{
		public bool HasValue { get; set; }
		public string MailingAddress { get; set; }
		public string Name { get; set; }
		public bool Paid { get; set; }
		public decimal TotalAmountDue { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is TitleResearchFeeSummaryModelForTemplates other))
			{
				return false;
			}
			return Equals(other);
		}

		protected bool Equals(TitleResearchFeeSummaryModelForTemplates other)
		{
			return HasValue == other.HasValue && string.Equals(MailingAddress, other.MailingAddress) && string.Equals(Name, other.Name) && Paid == other.Paid && TotalAmountDue == other.TotalAmountDue;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(HasValue, MailingAddress, Name, Paid, TotalAmountDue);
		}
	}
}