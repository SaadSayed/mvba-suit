using System.Diagnostics.CodeAnalysis;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[SuppressMessage("ReSharper", "UnusedAutoPropertyAccessor.Global")]
	public class RavenNonMvbaClient
	{
        public int Id { get; set; }
		public string TaxYear { get; set; }
		public int PartyId { get; set; }
		public decimal? TotalDue { get; set; }
		public bool AmountNotProvided { get; set; }
		public bool NoTaxesDue { get; set; }
	}
}