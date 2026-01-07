using JetBrains.Annotations;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	public class RavenBankruptcyParticipant
	{
        [CanBeNull]
		public string SSN { get; set; }
        [NotNull]
        public RavenBankruptcyParticipantAKA[] OtherNames { get; set; } = {};
		public int ParticipantId { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string ParticipantType { get; set; } = null;
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string Name { get; set; } = null;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public string CorporateTaxId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public string Email { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public RavenPhone Fax { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public RavenPhone Phone { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public RavenUsAddress Address { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [NotNull]
        public int[] AttorneyIds { get; set; } = {};
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int DisplayOrderNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [CanBeNull]
		public string ServiceType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool Inactive { get; set; }
	}
}