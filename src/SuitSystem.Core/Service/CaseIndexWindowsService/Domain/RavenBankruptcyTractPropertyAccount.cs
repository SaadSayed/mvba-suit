using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyTractPropertyAccount
    {
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string AccountNumber { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int PropertyAccountId { get; set; }
		public bool Inactive { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public string AssessedName { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string LegalDescription { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string EnterprisePropertyAccountId { get; set; }
        [CanBeNull]
        public string AccountType { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public RavenUsAddress SitusAddress { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string JurisdictionKey { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public int[] LinkedClaimIds { get; set; } = {};
        [NotNull]
		public RavenBankruptcyTaxRecord[] BankruptcyTaxRecords { get; set; } = {};
        [NotNull]
        public RavenBankruptcyClaimTaxRecord[] BankruptcyClaimTaxRecords { get; set; } = {};
        public decimal BaseTax { get; set; }
	}
}