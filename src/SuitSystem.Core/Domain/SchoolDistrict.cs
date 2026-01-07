using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	[UsedImplicitly]
	public class SchoolDistrict : DomainEntity<SchoolDistrict>, ICanSetCounty
	{
		[TrimmedValueMaxLength(SchoolDistrictMap.CommentsMaxLength)]
        [CanBeNull]
		public virtual string Comments { get; set; }
        [TrimmedValueMaxLength(SchoolDistrictMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
        [TrimmedValueMaxLength(SchoolDistrictMap.NumberMaxLength)]
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Number { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence, NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County County { get; set; } = null; // not null in the db
		public virtual bool Inactive { get; set; }
	}
}