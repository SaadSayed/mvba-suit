using System;

using MvbaCore;

using SuitSystem.Core.Service.YearTotalsReport;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	public class ClerkOrAttorneySignatureType : NamedConstant<ClerkOrAttorneySignatureType>
	{
		public static readonly ClerkOrAttorneySignatureType Clerk = new ClerkOrAttorneySignatureType("clerk", "Clerk");
		public static readonly ClerkOrAttorneySignatureType Attorney = new ClerkOrAttorneySignatureType("attorney", "Attorney");

		private ClerkOrAttorneySignatureType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}

	public class TaxStatisticsType : NamedConstant<TaxStatisticsType>
	{
		public static readonly TaxStatisticsType Cancelled = new TaxStatisticsType("cancelled", x => x.CanceledBaseTax, x => x.CanceledTaxRecordCount, x => 0);
		public static readonly TaxStatisticsType Outstanding = new TaxStatisticsType("outstanding", x => x.OutstandingBaseTax, x => x.OutstandingTaxRecordCount, x => x.OutstandingPropertyCount);
		public static readonly TaxStatisticsType OutstandingMineral = new TaxStatisticsType("outstandingmineral", x => x.OutstandingMineralBaseTax, x => 0, x => x.OutstandingMineralPropertyCount);
		public static readonly TaxStatisticsType OutstandingPersonal = new TaxStatisticsType("outstandingpersonal", x => x.OutstandingPersonalBaseTax, x => 0, x => x.OutstandingPersonalPropertyCount);
		public static readonly TaxStatisticsType OutstandingReal = new TaxStatisticsType("outstandingreal", x => x.OutstandingRealBaseTax, x => 0, x => x.OutstandingRealPropertyCount);
		public static readonly TaxStatisticsType Paid = new TaxStatisticsType("paid", x => x.PaidBaseTax, x => x.PaidTaxRecordCount, x => 0);
		public static readonly TaxStatisticsType Total = new TaxStatisticsType("total", x => x.TotalBaseTax, x => x.TotalTaxRecordCount, x => x.PropertyCount);

		private TaxStatisticsType(string key, Func<YearTotalDetail, decimal> baseTax, Func<YearTotalDetail, int> itemCount, Func<YearTotalDetail, int> propertyCount)
		{
			BaseTax = baseTax;
			ItemCount = itemCount;
			PropertyCount = propertyCount;
			Add(key, this);
		}

		public Func<YearTotalDetail, decimal> BaseTax { get; }
		public Func<YearTotalDetail, int> ItemCount { get; }
		public Func<YearTotalDetail, int> PropertyCount { get; }
	}
}