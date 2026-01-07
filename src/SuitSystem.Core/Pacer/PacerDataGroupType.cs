using System;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Pacer
{
	public class PacerDataGroupType : NamedConstant<PacerDataGroupType>
	{
		public static readonly PacerDataGroupType Attorney = new PacerDataGroupType("attorney", 80, group => !Trustee.IsMatch(group) && !UsTrustee.IsMatch(group) && ((group.LastOrDefault(x => !x.TrimStart().StartsWith("TERMINATED"))?.TrimStart()??"").StartsWith("Email:") && !group.First().Contains("Debtor") || group.First().Contains("Attorney")));
		public static readonly PacerDataGroupType BankruptcyCourtAndCaseNumber = new PacerDataGroupType("bankruptcy-court-and-case-number", 10, group => group.Any(x=>x.EndsWith("Bankruptcy Court", StringComparison.OrdinalIgnoreCase) || x.IndexOf(" District ", StringComparison.OrdinalIgnoreCase) != -1));
		public static readonly PacerDataGroupType Chapter = new PacerDataGroupType("chapter", 20, group => group.Any(x => x.StartsWith("Assigned to:")));
		public static readonly PacerDataGroupType DateFiled = new PacerDataGroupType("date-filed", 30, group => group.Any(x => x.Contains("Date filed:")));
		public static readonly PacerDataGroupType Debtor = new PacerDataGroupType("debtor", 40, group =>
		{
			var line = group.First().Trim();
			return line == "Debtor" || line == "Debtor 1" || line == "Joint Debtor" || line == "Debtor In Possession";
		});
		[DefaultKey]
		public static readonly PacerDataGroupType Ignore = new PacerDataGroupType("ignore", int.MaxValue - 1, group =>
		{
			if (group.Any(x => x.TrimStart().StartsWith("TERMINATED")))
			{
				return true;
			}

			if (group.Types.Contains(LeadAttorney) ||
				group.Types.Contains(Attorney) ||
				group.Types.Contains(ReferenceToPreviousAttorney) ||
				group.Types.Contains(ProSeAttorney))
			{
				// hierarchical dependency, find the person this party represents
				var parent = group.Previous;
				while (!(parent.Types.Contains(Debtor) ||
					parent.Types.Contains(Trustee) ||
					parent.Types.Contains(UsTrustee) ||
					parent.Types.Contains(OtherParticipant)))
				{
					// this can't break because attorneys can only follow a party
					parent = parent.Previous;
				}

				return parent.Types.Contains(Ignore);
			}

			return false;
		});
		public static readonly PacerDataGroupType LeadAttorney = new PacerDataGroupType("leadattorney", 70, group => group.First().TrimStart().StartsWith("represented by"));
		public static readonly PacerDataGroupType OtherParticipant = new PacerDataGroupType("otherparticipant", 10000, group =>
		{
			var firstLine = group.First();
			if (firstLine.Contains(":"))
			{
				return false;
			}
			if (Debtor.IsMatch(group) || Trustee.IsMatch(group) || UsTrustee.IsMatch(group))
			{
				return false;
			}
			if (group.Next?.Types.Contains(LeadAttorney) == true)
			{
				return true;
			}
			if (firstLine.Contains("represented by"))
			{
				// represented by 	Michael B. Joseph - Chapter 13 Trustee 
				return false;
			}
			return new[]
			       {
				       "Agent",
				       "Claim", // Claims, Claimant
				       "Committee",
				       "Creditor",
				       "Debtor",
				       "Defendant",
				       "Designee",
				       "Foreign",
				       "Joint",
				       "Liquidat", // Liquidator, Liquidating
				       "Petitioning",
				       "Plaintiff",
				       "Representative",
				       "Trustee"
			       }.Any(firstLine.Contains);
		});
		public static readonly PacerDataGroupType ProSeAttorney = new PacerDataGroupType("proseattorney", 100, group =>
		{
			if (!group.Skip(1).Any())
			{
				return false;
			}
			return group.Skip(1).First().Contains("PRO SE");
		});
		public static readonly PacerDataGroupType ReferenceToPreviousAttorney = new PacerDataGroupType("attorneyreference", 90, group => (group.LastOrDefault(x => !x.TrimStart().StartsWith("TERMINATED"))?.Trim()??"").Equals("(See above for address)"));
		public static readonly PacerDataGroupType Status = new PacerDataGroupType("status", 25, group => group.Any(x => x.StartsWith("Date dismissed") || x.StartsWith("Date Plan Confirmed") || x.StartsWith("Date terminated")));
		public static readonly PacerDataGroupType Trustee = new PacerDataGroupType("trustee", 50, group => group.First().StartsWith("Trustee"));
		public static readonly PacerDataGroupType Unknown = new PacerDataGroupType("unknown", int.MaxValue, group => !group.Types.Any());
		public static readonly PacerDataGroupType UsTrustee = new PacerDataGroupType("ustrustee", 60, group =>
		{
			var trimmed = group.First().TrimStart();
			return trimmed.StartsWith("U.S. Trustee") || trimmed.StartsWith("US Trustee");
		});

		private PacerDataGroupType(string key, int searchOrder, Func<PacerDataGroup, bool> isMatch)
		{
			SearchOrder = searchOrder;
			IsMatch = isMatch;
			Add(key, this);
		}

		public Func<PacerDataGroup, bool> IsMatch { get; }
		public int SearchOrder { get; }
	}
}