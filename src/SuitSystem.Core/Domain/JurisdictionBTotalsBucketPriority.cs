using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class JurisdictionBTotalsBucketPriority : DomainEntity<JurisdictionBTotalsBucketPriority>, IDisplayOrder, ICanSetJurisdiction
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db
        [NaturalKey]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BTotalsBucketType BTotalsBucketType { get; set; } = null; // not null in the db
		public virtual int DisplayOrderNumber { get; set; }
	}
}