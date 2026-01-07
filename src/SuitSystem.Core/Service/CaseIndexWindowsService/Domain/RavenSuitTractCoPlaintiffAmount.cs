using System;
using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class RavenSuitTractCoPlaintiffAmount
	{
		public decimal BaseAmount { get; set; }
		public int CoPlaintiffAmountId { get; set; }
		public decimal CollectionFee { get; set; }
		public int CommonCoPlaintiffAmountTypeId { get; set; }
		public decimal CurrentTotalDue { get; set; }
		public DateTime? DelinquencyDate { get; set; }
		public DateTime? DueDate { get; set; }
		public decimal InterestDue { get; set; }
		public decimal NextTotalDue { get; set; }
		public decimal PenaltyDue { get; set; }
		public int Year { get; set; }
	}
}