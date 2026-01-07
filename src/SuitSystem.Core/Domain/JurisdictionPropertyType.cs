using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class JurisdictionPropertyType : DomainEntity<JurisdictionPropertyType>, ICanSetJurisdiction
    {
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db
        [NaturalKey]
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        [TrimmedValueMaxLength(JurisdictionPropertyTypeMap.DescriptionMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Description { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [TrimmedValueMaxLength(JurisdictionPropertyTypeMap.SortTypeMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string SortType { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(JurisdictionPropertyTypeMap.PrintGroupMaxLength)]
        [CanBeNull]
		public virtual string PrintGroup { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(JurisdictionPropertyTypeMap.GeoNumberMaskMaxLength)]
        [CanBeNull]
        public virtual string GeoNumberMask { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(JurisdictionPropertyTypeMap.AccountNumberMaskMaxLength)]
        [CanBeNull]
        public virtual string AccountNumberMask { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool AcctMaskRightJustified { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool GeoMaskRightJustified { get; set; }
	}
}