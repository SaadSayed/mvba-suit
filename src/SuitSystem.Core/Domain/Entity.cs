using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Entity : KeyEntity<Entity>, ICanSetJurisdiction
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        [TrimmedValueMaxLength(EntityMap.ContractLongNameMaxLength)]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string ContractLongName { get; set; } = null; // not null in the db
        [CanBeNull]
		public virtual ContractStatus ContractStatus { get; set; }
        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [TrimmedValueMaxLength(EntityMap.EntityCodeMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string EntityCode { get; set; } = null; // not null in the db
		public virtual bool IsActive { get; set; }
		public virtual int? ProcessingSequence { get; set; }
        [NotNull]
		public override string Key
		{
			get => CreateKey(Jurisdiction.Key, EntityCode);
			set { }
		}
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Jurisdiction Jurisdiction { get; set; } = null; // not null in the db

        [NotNull]
        public static string CreateKey(string jurisdictionKey, string entityCode)
        {
            return jurisdictionKey + "-" + entityCode;
        }

    }
}