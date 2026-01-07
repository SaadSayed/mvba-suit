using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Party")]
	public class RavenSuitParty : IDisplayOrder, IRavenChildObject
	{
		public int PartyId { get; set; }

		public int GetDbId()
		{
			return PartyId;
		}

		public int DisplayOrderNumber { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool AttachedServiceParty { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string ClientSubjurisdictionKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string ClientType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int? CoPlaintiffId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EFileTexasGuid { get; set; }
		[CanBeNull]
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public RavenNonMvbaAttorney ExternalAttorney { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public bool Inactive { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Name { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string PartyType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int[] TractIds { get; set; }
	}
}