using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Hold : KeyEntity<Hold>
	{
		[TrimmedValueMaxLength(HoldMap.DescriptionMaxLength)]
        [CanBeNull]
		public virtual string Description { get; set; }
		[TrimmedValueMaxLength(HoldMap.HoldCodeMaxLength)]
        [CanBeNull]
        public virtual string HoldCode { get; set; }
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(HoldMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
		public virtual int Priority { get; set; }
		public virtual bool ReportingOnly { get; set; }
		public virtual bool IsDataload { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public override string Key { get; set; } = null; // not null in the db

        [CanBeNull]
        [ContractAnnotation("name:null => null; name:notnull => notnull")]
        public static string CreateKey([CanBeNull] string name)
        {
            return name?.Replace(" ", "");
        }
    }
}