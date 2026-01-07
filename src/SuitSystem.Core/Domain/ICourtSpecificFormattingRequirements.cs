namespace SuitSystem.Core.Domain
{
	public interface ICourtSpecificFormattingRequirements
	{
		bool CapitalizePartyNamesAndAddressesWhenFiling { get; }
		bool RemovePunctuationFromPartyNamesAndAddressesWhenFiling { get; }
	}
}