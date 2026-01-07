using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class FeeType : NamedConstant<FeeType>
	{
		public static readonly FeeType CollectionFee = new FeeType("collection", "Collection Cost Penalty (Texas Property Tax Code Sec. 33.07, 33.08)", "3307 Fee");
		public static readonly FeeType EarlyCollectionFee = new FeeType("earlyCollection", "Early Collection Fee (Texas Property Tax Code Sec. 33.11)", "3311 Fee");
		public static readonly FeeType None = new FeeType("none", "None", "Not Applicable");
		public static readonly FeeType SuitFee = new FeeType("suit", "Suit Fee (Texas Property Tax Code Sec. 33.48)", "Attorney Fee");
		public static readonly FeeType BankruptcyCollectionFee = new FeeType("bankruptcyCollection", "Bankruptcy Collection Fee (Texas Property Tax Code Sec. 33.48)", "Attorney Fee");

		private FeeType([NotNull] string databaseKey, [NotNull] string description, [NotNull] string messageDescription)
		{
			Add(databaseKey, this);
			Description = description;
			MessageDescription = messageDescription;
		}

		[NotNull]
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }

		[NotNull]
		public string MessageDescription { get; }
	}
}