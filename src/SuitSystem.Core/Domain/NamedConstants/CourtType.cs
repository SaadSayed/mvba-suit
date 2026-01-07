using Antlr.Runtime.Misc;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class CourtType : NamedConstant<CourtType>
	{
		public static readonly CourtType CountyCourtAtLaw = new CourtType("County Court At Law", "County Court At Law", cn=> $"County Court At Law{(cn == "0" ? "" : " No. "+cn)}", cn=> $"County Court At Law{(cn == "0" ? "" : " No. "+cn)}", ClerkType.CountyClerk);
		[DefaultKey]
		public static readonly CourtType District = new CourtType("district", "District Court", cn=>cn+" District Court", cn=>cn+" Judicial District", ClerkType.DistrictClerk);

		private CourtType(string key, string description, Func<string,string> getDescriptionWithCourtNumber, Func<string,string> getDescriptionWithCourtNumberForStyling, ClerkType clerkType)
		{
			Description = description;
			GetDescriptionWithCourtNumber = getDescriptionWithCourtNumber;
			GetDescriptionWithCourtNumberForStyling = getDescriptionWithCourtNumberForStyling;
			ClerkType = clerkType;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public ClerkType ClerkType { get; }
		public string Description { get; }
		private Func<string, string> GetDescriptionWithCourtNumber { get; }
		private Func<string, string> GetDescriptionWithCourtNumberForStyling { get; }

		public string GetDescriptionForStyling(string courtNumber)
		{
			return GetDescriptionWithCourtNumberForStyling(courtNumber);
		}
	}
}