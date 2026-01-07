using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	public interface IHaveAttorneyForText
	{
		string AttorneysForText { get; }
	}

	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class Attorney : KeyEntity<Attorney>, IHaveAttorneyForText
    {
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Office Office { get; set; } = null; // not null in the db
        public virtual bool Active { get; set; }
        [RequiresNonNullValueForPersistence]
        [NaturalKey]
        [TrimmedValueMaxLength(AttorneyMap.BarNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string BarNumber { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(AttorneyMap.EmailAddressMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string EmailAddress { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(AttorneyMap.InitialsMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Initials { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(AttorneyMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        public virtual bool IsLitigationAttorney { get; set; }
        [CanBeNull]
        public virtual Phone Phone { get; set; }
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(AttorneyMap.SignatureMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Signature { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(AttorneyMap.SignatureFontMaxLength)]
        [CanBeNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string SignatureFont { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(AttorneyMap.SignatureEmailMaxLength)]
        [CanBeNull]
        public virtual string SignatureEmail { get; set; }
        [TrimmedValueMaxLength(AttorneyMap.EFileTexasGuidMaxLength)]
        [CanBeNull]
        public virtual string EFileTexasGuid { get; set; }
        [TrimmedValueMaxLength(AttorneyMap.EFileTexasServiceContactGuidMaxLength)]
        [CanBeNull]
        public virtual string EFileTexasServiceContactGuid { get; set; }
        [TrimmedValueMaxLength(AttorneyMap.EFileTexasServiceContactEmailMaxLength)]
        [CanBeNull]
        public virtual string EFileTexasServiceContactEmail { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public virtual DateTime? EFileTexasServiceContactLastUpdated { get; set; }

        public virtual bool IsValid()
        {
            return !string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Signature) ||
                   // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                   !string.IsNullOrEmpty(BarNumber);
        }

        public virtual bool CanFileCases => !string.IsNullOrEmpty(EFileTexasGuid);
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual Gender Gender { get; set; } = Gender.GetDefault();

        [TrimmedValueMaxLength(AttorneyMap.KeyMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public override string Key { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(AttorneyMap.LoginNameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string LoginName { get; set; } = null; // not null in the db
		[TrimmedValueMaxLength(AttorneyMap.CourtesyTitleMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CourtesyTitle { get; set; } = null; // not null in the db
		public virtual bool IsDefaultBankruptcyAttorney { get; set; }
		public virtual int EnterpriseId { get; set; }
        [NotNull]
        public virtual string AttorneysForText => "Attorneys for"; // mvba attorney
	}
}