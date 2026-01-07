using System;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Extensions
{
	public static class TaxRecordExtensions
	{
		public static bool IsCanceled(this TaxRecord taxRecord)
		{
			return CancelIndicatorType.Yes.Key.Equals(taxRecord.CancelIndicator, StringComparison.CurrentCultureIgnoreCase);
		}

		public static bool IsHalfPayCurrentYear(this TaxRecord taxRecord, int currentHalfPayYear)
		{
			if (taxRecord.TaxYear != currentHalfPayYear)
				return false;
			return IsHalfPay(taxRecord);
		}

		public static bool IsHalfPay(this TaxRecord taxRecord)
		{
			return PaidIndicatorType.Half.Key.Equals(taxRecord.PaidIndicator, StringComparison.CurrentCultureIgnoreCase);
		}

		public static bool IsInsolvent(this TaxRecord taxRecord)
		{
			return CancelIndicatorType.Insolvent.Key.Equals(taxRecord.CancelIndicator, StringComparison.CurrentCultureIgnoreCase);
		}

		public static bool IsPaid(this TaxRecord taxRecord)
		{
			return PaidIndicatorType.Yes.Key.Equals(taxRecord.PaidIndicator, StringComparison.CurrentCultureIgnoreCase);
		}

		public static bool IsQuarterPay(this TaxRecord taxRecord)
		{
			return PaidIndicatorType.Quarter.Key.Equals(taxRecord.PaidIndicator, StringComparison.CurrentCultureIgnoreCase);
		}

		public static bool IsQuarterPayCurrentYear(this TaxRecord taxRecord, int currentQuarterPayYear)
		{
			var isQuarterPay = IsQuarterPay(taxRecord);
			if (!isQuarterPay)
			{
				return false;
			}
			if (taxRecord.TaxYear != currentQuarterPayYear)
				return false;
			return true;
		}
	}
}