using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Citation : DomainEntity<Citation>, ICanSetDefendant
	{
		[NaturalKey]
		public virtual DateTime? CitationDate { get; set; }

        [CanBeNull]
        [TrimmedValueMaxLength(CitationMap.CommentsMaxLength)]
		public virtual string Comments { get; set; }

		public virtual DateTime? FirstPublicationDate { get; set; }

		public virtual bool HasBeenIssuedCitation => CitationDate.HasValue;
		public virtual bool HasBeenServed => Outcome == ServiceOutcomeType.Served;
		public virtual DateTime? IssueDate { get; set; }
		[CanBeNull]
        public virtual Newspaper Newspaper { get; set; }

        [CanBeNull]
		public virtual ServiceOutcomeType Outcome { get; set; }

		public virtual DateTime? OutcomeDate { get; set; }

		public virtual DateTime? ReturnDate { get; set; }
		public virtual DateTime? SecondPublicationDate { get; set; }

        [CanBeNull]
		public virtual SecretaryOfStateType SecretaryOfStateType { get; set; }

        [NaturalKey]
        [TrimmedValueMaxLength(CitationMap.ServiceAddressMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string ServiceAddress { get; set; } = ""; // not null in the db

        [CanBeNull]
		[TrimmedValueMaxLength(CitationMap.ServicePartyMaxLength)]
		public virtual string ServiceParty { get; set; }

        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual ServicePartyType ServicePartyType { get; set; } = null; // there's only 1 in the db that is null

        [CanBeNull]
        public virtual ServiceType ServiceType { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Defendant Defendant { get; set; } = null; // not null in the db
    }
}