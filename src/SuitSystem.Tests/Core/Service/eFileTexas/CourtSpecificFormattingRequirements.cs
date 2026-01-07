using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Service.eFileTexas
{
	public class CourtSpecificFormattingRequirements : ICourtSpecificFormattingRequirements
	{
		public bool CapitalizePartyNamesAndAddressesWhenFiling { get; set; }
		public bool RemovePunctuationFromPartyNamesAndAddressesWhenFiling { get; set; }
	}
}