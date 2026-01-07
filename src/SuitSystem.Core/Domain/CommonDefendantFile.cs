using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	public interface IEntityFile
	{
		string Description { get; set; }
		User CreatedBy { get; set; }
		string FileName { get; set; }
		DateTime CreateDate { get; set; }
		User UpdatedBy { get; set; }
		DateTime? UpdateDate { get; set; }
	}

	[DomainEntityUIDescription("Common Defendant File")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CommonDefendantFile : DomainEntity<CommonDefendantFile>, ICanSetCommonDefendant, IEntityFile
    {
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CommonDefendant CommonDefendant { get; set; } = null;
        [TrimmedValueMaxLength(CommonDefendantFileMap.DescriptionMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string Description { get; set; } = ""; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
		public virtual DateTime CreateDate { get; set; }
        [CanBeNull]
		public virtual User UpdatedBy { get; set; }
		public virtual DateTime? UpdateDate { get; set; }

        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CommonDefendantFileMap.FileNameLength)]
        [NotNull]
        public virtual string FileName { get; set; } = ""; // not null in the db
		public virtual bool IsPublic { get; set; }
	}
}