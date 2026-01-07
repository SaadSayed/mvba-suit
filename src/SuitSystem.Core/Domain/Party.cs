using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
    // ReSharper disable ClassWithVirtualMembersNeverInherited.Global
    public class Party : DomainEntity<Party>, IDisplayOrder, ICanBeDismissed, ICanSetCase
    // ReSharper restore ClassWithVirtualMembersNeverInherited.Global
    {
        [CanBeNull]
        private SuitCaseEntityType _partyType;
        [CanBeNull]
        private IList<NonMvbaClientTract> _tracts;
        [CanBeNull]
        private IPersistentList<NonMvbaClientTract> _wrappedTracts;
        public virtual bool AttachedServiceParty { get; set; } // field also contains nulls in the db but seems to load as False
        [CanBeNull]
        public virtual Subjurisdiction ClientSubjurisdiction { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual ClientType ClientType { get; set; } = ClientType.NonMvbaClient; // not null in the db
        [CanBeNull]
        public virtual CommonCoPlaintiff CoPlaintiff { get; set; }
        [TrimmedValueMaxLength(PartyMap.EFileTexasGuidMaxLength)]
        [CanBeNull]
        public virtual string EFileTexasGuid { get; set; }
        [CanBeNull]
        public virtual NonMvbaAttorney ExternalAttorney { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(PartyMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual SuitCaseEntityType PartyType
        {
            get => _partyType ?? (_partyType = SuitCaseEntityType.Default);
            set => _partyType = value;
        }
        [NotNull]
        public virtual IList<NonMvbaClientTract> Tracts => (_wrappedTracts ?? (_wrappedTracts = _tracts.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_tracts = _tracts ?? new List<NonMvbaClientTract>());
		public virtual bool Inactive { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in the db

        public virtual int DisplayOrderNumber { get; set; }
        public virtual bool InterventionWasFiled { get; set; }
        public virtual DateTime? InterventionDate { get; set; }
    }
}