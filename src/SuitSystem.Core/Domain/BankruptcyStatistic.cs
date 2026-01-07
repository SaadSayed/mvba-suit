using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyStatistic : DomainEntity<BankruptcyStatistic>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		public virtual string AccountNumber { get; set; }
		public virtual bool? Amended { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Attorney Attorney { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db
		public virtual decimal BaseTax { get; set; }
        /// <summary>
        ///     applies to Case statistics
        /// </summary>
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitCaseEventType CaseEventType { get; set; } = null; // not null in the db

        [TrimmedValueMaxLength(BankruptcyStatisticMap.CaseNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CaseNumber { get; set; } = null; // not null in the db
		public virtual DateTime CreateDate { get; set; }
        /// <summary>
        ///     applies to Document Generation statistics
        /// </summary>
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual DocumentType DocumentType { get; set; } = null; // not null in  the db
		/// <summary>
		///     applies to Case statistics
		/// </summary>
		public virtual DateTime EventDate { get; set; } // not null in the db
        [TrimmedValueMaxLength(BankruptcyStatisticMap.JurisdictionCodeMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string JurisdictionCode { get; set; } = null; // not null in the db
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User Operator { get; set; } = null; // not null in the db
		/// <summary>
		///     applies to Document Generation statistics
		/// </summary>
		[CanBeNull]
		public virtual BankruptcyPropertyAccount PropertyAccount { get; set; }
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual StatisticType StatisticType { get; set; } = null; // not null in the db
        [CanBeNull]
        public virtual Subjurisdiction Subjurisdiction { get; set; }
		[TrimmedValueMaxLength(BankruptcyStatisticMap.SubjurisdictionCodeMaxLength)]
        [CanBeNull]
        public virtual string SubjurisdictionCode { get; set; }
		public virtual decimal TotalDue { get; set; }
	}
}