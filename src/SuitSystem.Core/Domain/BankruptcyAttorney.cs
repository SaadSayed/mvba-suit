using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Bankruptcy Attorney")]
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class BankruptcyAttorney : DomainEntity<BankruptcyAttorney>, ICanSetBankruptcyCase, IDisplayOrder
	{
        [CanBeNull]
		private IList<Participant> _representedParties;
        [CanBeNull]
        private IPersistentList<Participant> _wrappedRepresentedParties;

        [CanBeNull]
        public virtual Address Address { get; set; }
		[TrimmedValueMaxLength(BankruptcyAttorneyMap.EmailMaxLength)]
        [CanBeNull]
		public virtual string Email { get; set; }
        [CanBeNull]
        public virtual Phone Fax { get; set; }

		[TrimmedValueMaxLength(BankruptcyAttorneyMap.FirmNameMaxLength)]
        [CanBeNull]
        public virtual string FirmName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public virtual bool Inactive { get; set; }
		public virtual bool IsProSe { get; set; }
		[NaturalKey]
        [RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(BankruptcyAttorneyMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        public virtual bool ParticipantTypeIsUncertain { get; set; }
        [CanBeNull]
        public virtual Phone Phone { get; set; }

		public virtual IList<Participant> RepresentedParties => (_wrappedRepresentedParties ?? (_wrappedRepresentedParties = _representedParties.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_representedParties = _representedParties ?? new List<Participant>());
        [CanBeNull]
        public virtual BankruptcyServiceType ServiceType { get; set; }
        [NaturalKey]
        // [NotNull]
        [RequiresNonNullValueForPersistence]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db
		public virtual int DisplayOrderNumber { get; set; }
	}
}