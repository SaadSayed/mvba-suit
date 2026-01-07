using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public enum MobileHomeLienActionType
	{
		Delete,
		Keep
	}
	[UsedImplicitly]
	public class MobileHomeLienCategory : NamedConstant<MobileHomeLienCategory>
	{
		public static readonly MobileHomeLienCategory NotInEnterprise = new MobileHomeLienCategory("not-in-enterprise", "Delete - Not in Enterprise", 1, MobileHomeLienActionType.Delete);
		public static readonly MobileHomeLienCategory TaxesPaid = new MobileHomeLienCategory("taxes-paid", "Delete - Taxes Paid", 2, MobileHomeLienActionType.Delete);
		public static readonly MobileHomeLienCategory PayoutOrDeferral = new MobileHomeLienCategory("payout-deferral", "Keep - Payout/Deferral", 3, MobileHomeLienActionType.Keep);
		public static readonly MobileHomeLienCategory UnderBankruptcy = new MobileHomeLienCategory("under-bankruptcy", "Keep - Under Bankruptcy", 4, MobileHomeLienActionType.Keep);
		public static readonly MobileHomeLienCategory UnderJudgment = new MobileHomeLienCategory("under-judgment", "Keep - Under judgment", 5, MobileHomeLienActionType.Keep);
		public static readonly MobileHomeLienCategory UnderSuit = new MobileHomeLienCategory("under-suit", "Keep - Under suit", 6, MobileHomeLienActionType.Keep);
		public static readonly MobileHomeLienCategory NoReasonToKeep = new MobileHomeLienCategory("no-reason-to-keep", "Delete - No reason to keep", 7, MobileHomeLienActionType.Delete);

		private MobileHomeLienCategory(string key, string description, int testOrder, MobileHomeLienActionType actionType)
		{
			Description = description;
			TestOrder = testOrder;
			ActionType = actionType;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int TestOrder { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public MobileHomeLienActionType ActionType { get; }
	}
}
