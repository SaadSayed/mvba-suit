using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class Statistic : DomainEntity<Statistic>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		[TrimmedValueMaxLength(StatisticMap.AccountNumberMaxLength)]
        [CanBeNull]
		public virtual string AccountNumber { get; set; }
		public virtual decimal BaseTax { get; set; } 
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual Attorney CaseAttorney { get; set; }

        [TrimmedValueMaxLength(StatisticMap.CaseControlNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CaseControlNumber { get; set; } = null; // not null in the db
        /// <summary>
        ///     applies to Case statistics
        /// </summary>
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitCaseEventType CaseEventType { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual LegalAssistant CaseLegalAssistant { get; set; }
		[TrimmedValueMaxLength(StatisticMap.CauseNumberMaxLength)]
        [CanBeNull]
		public virtual string CauseNumber { get; set; }
		public virtual DateTime CreateDate { get; set; } // not null in the db
        [CanBeNull]
        public virtual Defendant Defendant { get; set; }
        [TrimmedValueMaxLength(StatisticMap.DefendantNameMaxLength), CanBeNull]
        public virtual string DefendantName { get; set; }
		/// <summary>
		///     applies to Document Generation statistics
		/// </summary>
		[NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual DocumentType DocumentType { get; set; } = null; // not null in the db
        /// <summary>
        ///     applies to Case statistics
        /// </summary>
        public virtual DateTime? EventDate { get; set; }
        [TrimmedValueMaxLength(StatisticMap.JurisdictionCodeMaxLength), NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string JurisdictionCode { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(StatisticMap.LetterTypeMaxLength), NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string LetterType { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User Operator { get; set; } = null; // not null in the db
        /// <summary>
        ///     applies to Document Generation statistics
        /// </summary>
        [CanBeNull]
        public virtual TractPropertyAccount PropertyAccount { get; set; }
		[NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual StatisticType StatisticType { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Subjurisdiction Subjurisdiction { get; set; } = null; // not null in the db
        [TrimmedValueMaxLength(StatisticMap.SubjurisdictionCodeMaxLength), NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string SubjurisdictionCode { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual SuitType SuitType { get; set; }
		public virtual decimal TotalDue { get; set; } 
	}
}