using System;

using MvbaCore;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class TractSaleStatus : NamedConstant<TractSaleStatus>
	{
		public static readonly TractSaleStatus BidInTrust = new TractSaleStatus("bidintrust", "Bid In Trust", SaleEventType.TractBidInTrust, true, s => s.NumberOfPropertiesBidInTrust++);
		public static readonly TractSaleStatus Reactivated = new TractSaleStatus("reactivated", "Reactivated", SaleEventType.TractReactivated, false, s => { });
		[DefaultKey]
		public static readonly TractSaleStatus SalePending = new TractSaleStatus("salepending", "Sale Pending", SaleEventType.TractSalePending, true, s => s.NumberOfPropertiesStillPending++);
		public static readonly TractSaleStatus Sold = new TractSaleStatus("sold", "Sold", SaleEventType.TractSold, true, s => s.NumberOfPropertiesSold++);
		public static readonly TractSaleStatus Withdrawn = new TractSaleStatus("withdrawn", "Withdrawn", SaleEventType.TractWithdrawn, true, s => s.NumberOfPropertiesWithdrawn++);

		private TractSaleStatus(string key, string description, SaleEventType saleEventType, bool canBeDisplayed, Action<SaleStatisticDto> updateStatisticDto)
		{
			Description = description;
			SaleEventType = saleEventType;
			CanBeDisplayed = canBeDisplayed;
			UpdateStatisticDto = updateStatisticDto;
			Add(key, this);
		}

		public string Description { get; }
		public bool CanBeDisplayed { get; }
		public SaleEventType SaleEventType { get; }

		public Action<SaleStatisticDto> UpdateStatisticDto { get; }
	}

	public class ReasonToRemoveTractFromSale : NamedConstant<ReasonToRemoveTractFromSale>
	{
		public static readonly ReasonToRemoveTractFromSale Delete = new ReasonToRemoveTractFromSale("delete", "Delete tract from sale", 2);
		[DefaultKey]
		public static readonly ReasonToRemoveTractFromSale Withdrawn = new ReasonToRemoveTractFromSale("withdraw", "Withdraw tract from sale", 1);

		private ReasonToRemoveTractFromSale(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
	}

	public class ReasonToRemoveCaseFromSetting : NamedConstant<ReasonToRemoveCaseFromSetting>
	{
		public static readonly ReasonToRemoveCaseFromSetting Delete = new ReasonToRemoveCaseFromSetting("delete", "Delete case from setting", 2);
		[DefaultKey]
		public static readonly ReasonToRemoveCaseFromSetting Withdrawn = new ReasonToRemoveCaseFromSetting("withdraw", "Withdraw case from setting", 1);

		private ReasonToRemoveCaseFromSetting(string key, string description, int displayOrderNumber)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			Add(key, this);
		}

		public string Description { get; }
		public int DisplayOrderNumber { get; }
	}
}