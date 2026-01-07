using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyClaimant
	{
		public int ClaimantId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string JurisdictionKey { get; set; } = null;
		public bool IsFullClaimant { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool Inactive { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int DisplayOrderNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ClientNoticeStatus { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public RavenBankruptcyClaim[] Claims { get; set; } = {};
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string JurisdictionName { get; set; } = null;
	}
}