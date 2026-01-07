using JetBrains.Annotations;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyAttorney : IDisplayOrder, IRavenChildObject
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Name { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public string FirmName { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string Email { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool ParticipantTypeIsUncertain { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        public int[] RepresentedPartyIds { get; set; } = {};
		public int DisplayOrderNumber { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string ServiceType { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public string Status { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool IsProSe { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool Inactive { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public RavenPhone Fax { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public RavenUsAddress Address { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
        public RavenPhone Phone { get; set; }
		public int BankruptcyAttorneyId { get; set; }
		public int GetDbId()
		{
			return BankruptcyAttorneyId;
		}
	}
}