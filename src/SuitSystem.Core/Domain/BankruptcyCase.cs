using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Domain
{
    [DomainEntityUIDescription("Bankruptcy Case")]
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class BankruptcyCase : DomainEntity<BankruptcyCase>
    {
        [CanBeNull]
        private IList<BankruptcyAttorney> _attorneys;
        [CanBeNull]
        private IList<BankruptcyCaseEvent> _bankruptcyCaseHistory;
        [CanBeNull]
        private IList<BankruptcyTract> _bankruptcyTracts;
        [CanBeNull]
        private IList<Case> _cases;
        [CanBeNull]
        private IList<Claimant> _claimants;
        [CanBeNull]
        private IList<AlternateBusinessName> _otherBusinessNames;
        [CanBeNull]
        private IList<Participant> _participants;
        [CanBeNull]
        private IPersistentList<BankruptcyAttorney> _wrappedAttorneys;
        [CanBeNull]
        private IPersistentList<BankruptcyCaseEvent> _wrappedBankruptcyCaseHistory;
        [CanBeNull]
        private IPersistentList<BankruptcyTract> _wrappedBankruptcyTracts;
        [CanBeNull]
        private IPersistentList<Case> _wrappedCases;
        [CanBeNull]
        private IPersistentList<Claimant> _wrappedClaimants;
        [CanBeNull]
        private IPersistentList<AlternateBusinessName> _wrappedOtherBusinessNames;
        [CanBeNull]
        private IPersistentList<Participant> _wrappedParticipants;

        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Claimant> ActiveClaimants
        {
            get { return new ReadOnlyList<Claimant>(Claimants.Where(x => x.IsFullClaimant && !x.Inactive).ToList()); }
        }

        [NotNull]
        public virtual IEnumerable<BankruptcyTract> ActiveTracts
        {
            get
            {
                var tracts = BankruptcyTracts.Where(x => !x.Inactive).Memoize();
                return tracts;
            }
        }

        public virtual IList<BankruptcyAttorney> Attorneys
        {
            get
            {
                return (_wrappedAttorneys ?? (_wrappedAttorneys = SetupBeforeAndAfterActions(_attorneys)))
                    .SetInternalList(_attorneys = _attorneys ?? new List<BankruptcyAttorney>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }
        [NotNull]
        public virtual IList<BankruptcyCaseEvent> BankruptcyCaseHistory => (_wrappedBankruptcyCaseHistory ?? (_wrappedBankruptcyCaseHistory = SetupBeforeAndAfterActions(_bankruptcyCaseHistory)))
            .SetInternalList(_bankruptcyCaseHistory = _bankruptcyCaseHistory ?? new List<BankruptcyCaseEvent>());

        public virtual IList<BankruptcyTract> BankruptcyTracts => (_wrappedBankruptcyTracts ?? (_wrappedBankruptcyTracts = SetupBeforeAndAfterActions(_bankruptcyTracts)))
            .SetInternalList(_bankruptcyTracts = _bankruptcyTracts ?? new List<BankruptcyTract>());


        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual AssetType AssetType { get; set; } = null; // not null in the db

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(BankruptcyCaseMap.CaseNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CaseNumber { get; set; } = null; // not null in the db

        public virtual IList<Case> Cases => (_wrappedCases ?? (_wrappedCases = _cases.SetupManyToManyBeforeAndAfterActions()))
            .SetInternalList(_cases = _cases ?? new List<Case>());

        public virtual DateTime? ChapterConversionDate { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual ChapterType ChapterType { get; set; } = null; // not null in the db
        public virtual IList<Claimant> Claimants
        {
            get
            {
                return (_wrappedClaimants ?? (_wrappedClaimants = SetupBeforeAndAfterActions(_claimants)))
                    .SetInternalList(_claimants = _claimants ?? new List<Claimant>())
                    .Sort((x, y) => string.CompareOrdinal(x.County.Name, y.County.Name))
                    .Sort((x, y) => x.Jurisdiction.DisplayOrderNumber.CompareTo(y.Jurisdiction.DisplayOrderNumber));
            }
        }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCourt Court { get; set; } = null; // not null in the db
        public virtual DateTime CreateDate { get; set; } // not null in the db
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual User CreatedBy { get; set; } = null; // not null in the db
        [RequiresNonNullValueForPersistence]
        [CanBeNull]
        public virtual DateTime? DateFiled { get; set; }

        public virtual IEnumerable<Participant> Debtors
        {
            get { return Participants.Where(x => x.ParticipantType == BankruptcyParticipantType.Debtor); }
        }
        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Claimant> InActiveClaimants
        {
            get { return new ReadOnlyList<Claimant>(Claimants.Where(x => x.IsFullClaimant && x.Inactive).ToList()); }
        }
        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<BankruptcyTract> InactiveTracts
        {
            get { return new ReadOnlyList<BankruptcyTract>(BankruptcyTracts.Where(x => x.Inactive).ToList()); }
        }
        public virtual IList<AlternateBusinessName> OtherBusinessNames
        {
            get
            {
                return (_wrappedOtherBusinessNames ?? (_wrappedOtherBusinessNames = SetupBeforeAndAfterActions(_otherBusinessNames)))
                    .SetInternalList(_otherBusinessNames = _otherBusinessNames ?? new List<AlternateBusinessName>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }

        public virtual IEnumerable<Participant> OtherParties
        {
            get
            {
                return Participants
                    .Where(x => x.ParticipantType != BankruptcyParticipantType.Debtor)
                    .Where(x => x != Trustee)
                    .Where(x => x != USTrustee);
            }
        }
        public virtual IList<Participant> Participants
        {
            get
            {
                return (_wrappedParticipants ?? (_wrappedParticipants = SetupBeforeAndAfterActions(_participants)))
                    .SetInternalList(_participants = _participants ?? new List<Participant>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }
        [NotNull]
        public virtual MvbaCore.Collections.IReadOnlyList<Claimant> PotentialClaimants
        {
            get { return new ReadOnlyList<Claimant>(Claimants.Where(x => !x.IsFullClaimant).ToList()); }
        }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Attorney SigningAttorney { get; set; } = null; // not null in the db

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyStatusType Status { get; set; } = null; // not null in the db
        public virtual DateTime? StatusDate { get; set; }
        [CanBeNull]
        public virtual Participant Trustee
        {
            get
            {
                return Participants
                    .FirstOrDefault(x => x.ParticipantType == BankruptcyParticipantType.Trustee);
            }
        }
        [CanBeNull]
        public virtual Participant USTrustee
        {
            get
            {
                return Participants
                    .FirstOrDefault(x => x.ParticipantType == BankruptcyParticipantType.USTrustee);
            }
        }
        public virtual DateTime? SuitsLastChecked { get; set; }
        public virtual DateTime? TaxesLastChecked { get; set; }

        [NotNull]
        public virtual string GetCaseDetails()
        {
            return $"{CaseNumber}: {Court.GetDescription()}";
        }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
            where T : class, ICanHaveNaturalKeys, ICanSetBankruptcyCase
        {
            return value.SetupBeforeAndAfterActions(x =>
            {
                x.BankruptcyCase = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.BankruptcyCase = null);
        }

        [CanBeNull]
        public virtual string GetLastActionCaseNumber()
        {
            return Status == BankruptcyStatusType.Dismissed ? null : CaseNumber;
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public virtual int Hash { get; set; }

        [TrimmedValueMaxLength(BankruptcyCaseMap.CaseAlertMaxLength)]
        [CanBeNull]
        public virtual string CaseAlert { get; set; }
        [TrimmedValueMaxLength(BankruptcyCaseMap.JudgeMaxLength)]
        [CanBeNull]
        public virtual string Judge { get; set; }
        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}