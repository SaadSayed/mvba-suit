using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Messaging;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
	[DomainEntityUIDescription("Firm Location")]
	[RavenDbCollectionName("ReferenceFirmLocation")]
	public class RavenReferenceFirmLocation : IHaveStringId
	{
        private List<RavenChangeHistory> _changeHistory;
        public const string NoFirmKey = "NOFIRM";
		/// <summary>
		/// this is a combined key
		/// </summary>
		public string ControlNumber { get; set; }
		/// <summary>
		/// A firm could have multiple locations. Locations will be tied to (at most) one firm...
		/// there shouldn't be a location tied to more than one firm.
		/// Some attorneys don't work for a firm. If we allow locations without firms, then
		/// we could tie the attorney to the location directly.
		/// If no firm, then we don't bring in firm information. 
		/// We just need to be able to support attorneys without a firm
		/// and keep in mind that they could later join a firm.... or do work on the side on their own.
		/// bugz: 100219
		/// </summary>
		[CanBeNull]
		public string ReferenceFirmControlNumber { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public string LocationName { get; set; } = "";
        [NotNull]
        public RavenUsAddress Address { get; set; } = new RavenUsAddress();
		[CanBeNull]
		public RavenPhone MainPhoneNumber { get; set; }
		[CanBeNull]
		public RavenPhone FaxNumber { get; set; }
		public string Id => ControlNumber.ToFullyQualifiedRavenDbId<RavenReferenceFirmLocation>();
		/// <summary>
		/// need to be able to delete/deactivate
		/// bugz: 100221
		/// </summary>
		public bool Inactive { get; set; }

        /// <summary>
        /// We should capture the user and date/timestamp when a new record is added or changed.
        /// </summary>
        [NotNull]
        public List<RavenChangeHistory> ChangeHistory
        {
            get => _changeHistory ?? (_changeHistory = new List<RavenChangeHistory>());
            set => _changeHistory = value;
        }
    }
}