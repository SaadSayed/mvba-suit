using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Firm Attorney")]
	[RavenDbCollectionName("ReferenceFirmAttorney")]
	public class RavenReferenceFirmAttorney : IHaveStringId
	{
		/// <summary>
		/// There should only be one attorney record per bar number.
		/// If the user doesn't provide a bar number, the record should not be added.
		/// bugz: 100219
		/// </summary>
		[NotNull]
		[RequiresNonNullValueForPersistence]
		public string BarNumber { get; set; } = "";
        [NotNull]
		[RequiresNonNullValueForPersistence]
		public string Name { get; set; } = "";
        [CanBeNull]
		public string EmailAddress { get; set; }
		public string Id => BarNumber.ToFullyQualifiedRavenDbId<RavenReferenceFirmAttorney>();

		/// <summary>
		/// need to be able to delete/deactivate
		/// bugz: 100221
		/// </summary>
		public bool Inactive { get; set; }
		/// <summary>
		/// We should capture the user and date/timestamp when a new record is added or changed.
		/// </summary>
		public List<RavenChangeHistory> ChangeHistory { get; set; }
		public List<string> Locations { get; set; }
	}
}