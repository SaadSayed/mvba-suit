using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Office : KeyEntity<Office>
	{
        [CanBeNull]
		public virtual Phone AlternatePhoneNumber { get; set; }
        [CanBeNull]
        public virtual Phone FaxPhoneNumber { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Address MailingAddress { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(OfficeMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(OfficeMap.OfficeCommentMaxLength)]
        [CanBeNull]
		public virtual string OfficeComment { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual OfficeType OfficeType { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Phone PhoneNumber { get; set; } = null; // not null in the db
        [CanBeNull]
		public virtual Address ShippingAddress { get; set; }
        [NotNull]
		public override string Key { 
			get => CreateKey(Name);
			set { }
		}

        [CanBeNull]
        [ContractAnnotation("name:null => null; name:notnull => notnull")]
        public static string CreateKey([CanBeNull] string name)
        {
            return name?.Replace(" ", "");
        }
    }
}