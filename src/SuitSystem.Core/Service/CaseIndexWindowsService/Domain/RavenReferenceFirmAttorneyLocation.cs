using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	/// <summary>
	/// An attorney could belong to multiple locations, both for the same firm and across different firms.
	/// bugz: 100219
	/// If the attorney moves to a new office, then add a location.
	/// bugz: 100220
	/// </summary>
	[DomainEntityUIDescription("Firm Attorney Location")]
	[RavenDbCollectionName("ReferenceFirmAttorneyLocation")]
	public class RavenReferenceFirmAttorneyLocation : IHaveStringId
    {
        [NotNull]
        public string BarNumber { get; set; } = "";
		[NotNull]
		public string LocationControlNumber { get; set; } = "";
        // ReSharper disable once MemberCanBePrivate.Global
        public string Key => BarNumber + "_" + LocationControlNumber;
		public string Id => Key.ToFullyQualifiedRavenDbId<RavenReferenceFirmAttorneyLocation>();
		/// <summary>
		/// need to be able to delete/deactivate
		/// bugz: 100221
		/// </summary>
		public bool Active { get; set; }

		/// <summary>
		/// We should capture the user and date/timestamp when a new record is added or changed.
		/// </summary>
		public List<RavenChangeHistory> ChangeHistory { get; set; }
	}
}