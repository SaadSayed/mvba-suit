using System;
using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;

using Hold = SuitSystem.Core.Domain.Hold;

namespace SuitSystem.Core.Common.Dataload
{
	public class BTotalsBucketType : NamedConstant<BTotalsBucketType>
	{
		public static readonly BTotalsBucketType AdLitigation = new BTotalsBucketType("adlitigation", "AD Litigation", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("AD Litigation")) == true, 10);
		public static readonly BTotalsBucketType BankruptcyCaseNumber = new BTotalsBucketType("bankruptcy", "Bankruptcy", propertyAccount => !propertyAccount.GetBankruptcyCaseNumber().IsNullOrEmpty(true), 3);
		public static readonly BTotalsBucketType CauseNumber = new BTotalsBucketType("cause", "Cause", propertyAccount => !propertyAccount.GetSuitCauseNumber().IsNullOrEmpty(true), 6);
		[DefaultKey]
		public static readonly BTotalsBucketType Default = new BTotalsBucketType("default", "Work in Progress", propertyAccount => true, 17);
		public static readonly BTotalsBucketType Exempt = new BTotalsBucketType("exempt", "Exempt", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Exempt")) == true, 9);
		public static readonly BTotalsBucketType HalfPay = new BTotalsBucketType("half", "Half", propertyAccount => propertyAccount.TaxRecords.Any(x => PaidIndicatorType.GetFor(x.PaidIndicator) == PaidIndicatorType.Half), 8);
		public static readonly BTotalsBucketType Hardship = new BTotalsBucketType("hardship", "Hardship", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Hardship")) == true, 12);
		public static readonly BTotalsBucketType HomesteadPayout = new BTotalsBucketType("homestead", "Homestead Payout", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Homestead Payout")) == true, 4);
		public static readonly BTotalsBucketType Insolvent = new BTotalsBucketType("insolvent", "Insolvent", propertyAccount => propertyAccount.TaxRecords.Any(x => CancelIndicatorType.GetFor(x.CancelIndicator) == CancelIndicatorType.Insolvent), 2);
		public static readonly BTotalsBucketType JudgmentDate = new BTotalsBucketType("judgment", "Judgment", propertyAccount => !(propertyAccount.GetJudgmentDate() is null), 5);
		public static readonly BTotalsBucketType Other = new BTotalsBucketType("other", "Other", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Other")) == true, 15);
		public static readonly BTotalsBucketType Over65 = new BTotalsBucketType("over65", "Over 65 Deferral", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Over 65 Deferral")) == true, 13);
		public static readonly BTotalsBucketType PayoutAgreement = new BTotalsBucketType("payoutagreement", "Payout Agreement", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Payout Agreement")) == true, 11);
		public static readonly BTotalsBucketType QuarterPay = new BTotalsBucketType("quarter", "Quarter", propertyAccount => propertyAccount.TaxRecords.Any(x => PaidIndicatorType.GetFor(x.PaidIndicator) == PaidIndicatorType.Quarter), 7);
		public static readonly BTotalsBucketType ReturnDate = new BTotalsBucketType("return", "Return", propertyAccount => !((propertyAccount.MvbaOwner ?? propertyAccount.TaxRollOwner)?.Address is null) && !((propertyAccount.MvbaOwner ?? propertyAccount.TaxRollOwner).Address?.ReturnDate is null), 16);
		public static readonly BTotalsBucketType TrustProperty = new BTotalsBucketType("trust", "Trust Property", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Trust Property")) == true, 1);
		public static readonly BTotalsBucketType UncollectibleBPP = new BTotalsBucketType("uncollectibleBPP", "Uncollectible BPP", propertyAccount => propertyAccount.Holds?.Any(y => y.HoldKey == Hold.CreateKey("Uncollectible BPP")) == true, 14);


		private BTotalsBucketType(string key, string description, Func<IBTotalsPropertyAccount, bool> isMatch, int defaultPriority)
		{
			Description = description;
			IsMatch = isMatch;
			DefaultPriority = defaultPriority;
			Add(key, this);
		}

		public int DefaultPriority { get; }
		public string Description { get; }
		public Func<IBTotalsPropertyAccount, bool> IsMatch { get; }
	}
}