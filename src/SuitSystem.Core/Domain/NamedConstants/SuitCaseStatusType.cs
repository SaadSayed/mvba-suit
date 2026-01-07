using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitCaseStatusType : NamedConstant<SuitCaseStatusType>
	{
		public static readonly SuitCaseStatusType Dismissed = new SuitCaseStatusType("dismissed", "Dismissed", "no judgment or sale - inactive", 5);
		public static readonly SuitCaseStatusType Judgment = new SuitCaseStatusType("judgment", "Judgment", "is pending and has judgment date, but no sale, active", 3);
		public static readonly SuitCaseStatusType Pending = new SuitCaseStatusType("pending", "Pending", "has cause number and file date, but no judgment or sale, active", 2);
		// ReSharper disable once MemberCanBePrivate.Global
		public static readonly SuitCaseStatusType PreSuit = new SuitCaseStatusType("presuit", "Pre-Suit", "no cause number or filing date", 1);
		public static readonly SuitCaseStatusType Released = new SuitCaseStatusType("released", "Released", "judgment, inactive", 6);
		public static readonly SuitCaseStatusType Sale = new SuitCaseStatusType("sale", "Sale", "is pending, has judgment and sale", 4);
		// ReSharper disable once MemberCanBePrivate.Global
		public static readonly SuitCaseStatusType Other = new SuitCaseStatusType("other", "Other", "other", 100);

		private SuitCaseStatusType(string key, string label, string description, int displayOrderNumber)
		{
			Label = label;
			Description = description;
			DisplayOrderNumber = displayOrderNumber;

			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		public int DisplayOrderNumber { get; }
		public string Label { get; }

		[NotNull]
		public static SuitCaseStatusType GetFor(Case @case)
		{
			if (!@case.Inactive)
			{
				if (@case.CauseNumber is null && !@case.FileDate.HasValue)
				{
					return PreSuit;
				}
				if (!(@case.CauseNumber is null) && @case.FileDate.HasValue && !@case.JudgmentDate.HasValue)
				{
					return Pending;
				}

				var numSalesWithCase = IoCUtility.GetInstance<IRepository>().ExecuteScalar(new CountSalesWithCaseScalarQuery(@case.Id));
				if (!(@case.CauseNumber is null) && @case.FileDate.HasValue && @case.JudgmentDate.HasValue && numSalesWithCase == 0)
				{
					return Judgment;
				}
				if (!(@case.CauseNumber is null) && @case.FileDate.HasValue && @case.JudgmentDate.HasValue && numSalesWithCase > 0)
				{
					return Sale;
				}
			}
			else // @case.InActive
			{
				return !@case.JudgmentDate.HasValue ? Dismissed : Released;
			}
			return Other;
		}
	}
}