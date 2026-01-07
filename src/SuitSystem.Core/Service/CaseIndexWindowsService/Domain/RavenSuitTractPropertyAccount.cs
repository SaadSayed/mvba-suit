using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenSuitTractPropertyAccount
	{
		public string AccountNumber { get; set; }
		public PropertyAccountType AccountType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string AssessedName { get; set; }
		public decimal BaseTax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string DeedReference { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string GeoNumber { get; set; }
		public bool Inactive { get; set; }
		public RavenSuitJudgmentTaxRecord[] JudgmentTaxRecords { get; set; }
		public decimal JudgmentTotalDue { get; set; }
		public string JurisdictionKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string LegalDescription { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int PropertyAccountId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public RavenUsAddress SitusAddress { get; set; }
		public RavenSuitTractTaxRecord[] TaxRecords { get; set; }
		public string EnterprisePropertyAccountId { get; set; }
	}
}