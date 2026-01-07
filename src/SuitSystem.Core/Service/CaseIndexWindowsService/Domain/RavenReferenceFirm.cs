using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Firm")]
	[RavenDbCollectionName("ReferenceFirm")]
	public class RavenReferenceFirm : IHaveStringId
    {
        /// <summary>
        /// A firm name, in theory, is unique. 
        /// bugz: 100219
        /// </summary>
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string Name { get; set; } = "";
		public string ControlNumber { get; set; }
		public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenReferenceFirm>();
		/// <summary>
		/// need to be able to delete/deactivate
		/// bugz: 100221
		/// </summary>
		public bool Inactive { get; set; }

		/// <summary>
		/// We should capture the user and date/timestamp when a new record is added or changed.
		/// </summary>
		public List<RavenChangeHistory> ChangeHistory { get; set; }
    }
}