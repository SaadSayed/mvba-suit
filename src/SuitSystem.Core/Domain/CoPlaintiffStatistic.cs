using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Co-Plaintiff Statistics")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class CoPlaintiffStatistic : DomainEntity<CoPlaintiffStatistic>
    {
        [NotNull]
        public virtual string AccountNumber { get; set; } = ""; // not null in the db
		public virtual decimal BaseAmount { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Attorney CaseAttorney { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CaseControlNumber { get; set; } = null; // not null in the db
		/// <summary>
		///     applies to Case statistics
		/// </summary>
		[NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitCaseEventType CaseEventType { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual LegalAssistant CaseLegalAssistant { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual string CauseNumber { get; set; }
		[NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CoPlaintiffAmountTypeName { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CoPlaintiffName { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CoPlaintiffTypeName { get; set; } = null; // not null in the db
        public virtual DateTime CreateDate { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Defendant Defendant { get; set; } = null; // not null in the db
        [NotNull]
        public virtual string DefendantName { get; set; } = ""; // not null in the db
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
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual County FilingCounty { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string LetterType { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User Operator { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual StatisticType StatisticType { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitType SuitType { get; set; } = null; // not null in the db
        public virtual decimal TotalDue { get; set; }
        /// <summary>
        ///     applies to Document Generation statistics
        /// </summary>
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual TractCoPlaintiff TractCoPlaintiff { get; set; } = null; // not null in the db
    }
}