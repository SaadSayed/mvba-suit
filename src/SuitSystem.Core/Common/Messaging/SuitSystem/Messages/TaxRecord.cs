using System;
using System.Collections.Generic;
using System.Text;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Extensions;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    public class TaxRecord
	{
		public decimal BaseTax { get; set; }
		public string CancelIndicator { get; set; }
		public DateTime? DelinquencyDate { get; set; }
		public decimal InterestSinkingTax { get; set; }
		public decimal MaintenanceOperationsTax { get; set; }
		public DateTime? CurrentDueDate { get; set; }
		public decimal CurrentPenaltyDue { get; set; }
		public decimal CurrentInterestDue { get; set; }
		public string CurrentFeeSource { get; set; }
		public decimal CurrentFeeDue { get; set; }
		public decimal CurrentTotalDue { get; set; }
		public DateTime? NextDueDate { get; set; }
		public decimal NextPenaltyDue { get; set; }
		public decimal NextInterestDue { get; set; }
		public string NextFeeSource { get; set; }
		public decimal NextFeeDue { get; set; }
		public decimal NextTotalDue { get; set; }
		public string PaidIndicator { get; set; }
		public string RollbackIndicator { get; set; }
		public string SubjurisdictionKey { get; set; }
		public int TaxYear { get; set; }
		public bool IsCurrentDelinquent => CurrentDueDate >= DelinquencyDate;

		public bool IsNextDelinquent => NextDueDate > DelinquencyDate;

		public bool IsClientTaxRecord { get; set; }

		public int Hash => HashString.GetHashCode();

		public string Key => SubjurisdictionKey + "_" + TaxYear;

		public static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder([NotNull] TaxRecord taxRecord)
		{
			yield return new Tuple<string, string, string>("SubjurisdictionKey", "SK", taxRecord.SubjurisdictionKey ?? "");
			yield return new Tuple<string, string, string>("TaxYear", "TY", taxRecord.TaxYear.ToString());
			yield return new Tuple<string, string, string>("BaseTax", "BT", taxRecord.BaseTax.GetHashCode().ToString());
			yield return new Tuple<string, string, string>("PaidIndicator", "PI", taxRecord.PaidIndicator ?? "");
			yield return new Tuple<string, string, string>("CancelIndicator", "CI", taxRecord.CancelIndicator ?? "");
			yield return new Tuple<string, string, string>("RollbackIndicator", "RI", taxRecord.RollbackIndicator ?? "");
			yield return new Tuple<string, string, string>("CurrentDueDate", "CDD", !(taxRecord.CurrentDueDate is null) ? taxRecord.CurrentDueDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
			yield return new Tuple<string, string, string>("NextDueDate", "NDD", !(taxRecord.NextDueDate is null) ? taxRecord.NextDueDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
			yield return new Tuple<string, string, string>("DelinquencyDate", "DD", !(taxRecord.DelinquencyDate is null) ? taxRecord.DelinquencyDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
			yield return new Tuple<string, string, string>("IsClientTaxRecord", "IC", taxRecord.IsClientTaxRecord.ToString());
			yield return new Tuple<string, string, string>("IsCurrentDelinquent", "ICD", taxRecord.IsCurrentDelinquent.ToString());
			yield return new Tuple<string, string, string>("IsNextDelinquent", "IND", taxRecord.IsNextDelinquent.ToString());
			yield return new Tuple<string, string, string>("MaintenanceOperationsTax", "M&O", taxRecord.MaintenanceOperationsTax.GetHashCode().ToString());
			yield return new Tuple<string, string, string>("InterestSinkingTax", "I&S", taxRecord.InterestSinkingTax.GetHashCode().ToString());
		}

		private string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var (_, item2, item3) in GetHashFieldValuesInOrder(this))
				{
					sb.AppendFormat("{0}:{1}\r\n", item2, item3);
				}
				return sb.ToString();
			}
		}
		public override string ToString()
		{
			var sb = new StringBuilder();
			foreach (var field in GetHashFieldValuesInOrder(this))
			{
				sb.AppendLine(field.Item3);
			}
			return sb.ToString();
		}
	}
}