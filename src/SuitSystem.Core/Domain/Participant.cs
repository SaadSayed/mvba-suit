using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Domain
{
    // ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
    public class Participant : DomainEntity<Participant>, ICanSetBankruptcyCase, IDisplayOrder
    {
        [CanBeNull]
        private IList<BankruptcyAttorney> _attorneys;
        [CanBeNull]
        private IList<AlternateName> _otherNames;
        [CanBeNull]
        private string _ssn;
        [CanBeNull]
        private IPersistentList<BankruptcyAttorney> _wrappedAttorneys;
        [CanBeNull]
        private IPersistentList<AlternateName> _wrappedOtherNames;

        [NaturalKey]
        [CanBeNull]
        public virtual Address Address { get; set; }
        // ReSharper disable ReturnTypeCanBeEnumerable.Global
        [NotNull]
        public virtual IList<BankruptcyAttorney> Attorneys
            // ReSharper restore ReturnTypeCanBeEnumerable.Global
            => (_wrappedAttorneys ?? (_wrappedAttorneys = _attorneys.SetupManyToManyBeforeAndAfterActions()))
				.SetInternalList(_attorneys = _attorneys ?? new List<BankruptcyAttorney>());
		[TrimmedValueMaxLength(ParticipantMap.CorporateTaxIdMaxLength)]
        [CanBeNull]
        public virtual string CorporateTaxId { get; set; }
        [TrimmedValueMaxLength(ParticipantMap.EmailMaxLength)]
        [CanBeNull]
        public virtual string Email { get; set; }
        [CanBeNull]
        public virtual Phone Fax { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public virtual bool Inactive { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(ParticipantMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in the db
        [NotNull]
        public virtual IList<AlternateName> OtherNames
        {
            get
            {
				return (_wrappedOtherNames ?? (_wrappedOtherNames = SetupBeforeAndAfterActions(_otherNames)))
					.SetInternalList(_otherNames = _otherNames ?? new List<AlternateName>())
                    .Sort((x, y) => x.DisplayOrderNumber.CompareTo(y.DisplayOrderNumber));
            }
        }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyParticipantType ParticipantType { get; set; } = null; // not null in the db

        [TrimmedValueMaxLength(ParticipantMap.ParticipantTypeMaxLength)]
        [CanBeNull]
        public virtual string CustomParticipantType { get; set; } = null;
        [CanBeNull]
        public virtual Phone Phone { get; set; }
        [TrimmedValueMaxLength(ParticipantMap.SSNMaxLength)]
        [CanBeNull]
        public virtual string SSN
        {
            get => _ssn;
            set
            {
				if (!(value is null))
				{
                    value = value
                        .Reverse()
                        .Where(char.IsDigit)
                        .Take(4)
                        .Reverse()
                        .AsString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        value = "xxx-xx-" + value;
                    }
                }
                _ssn = value;
            }
        }
        [CanBeNull]
        public virtual BankruptcyServiceType ServiceType { get; set; }
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual BankruptcyCase BankruptcyCase { get; set; } = null; // not null in the db
        public virtual int DisplayOrderNumber { get; set; }

        private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
            where T : class, ICanHaveNaturalKeys, ICanSetParticipant
        {
            return value.SetupBeforeAndAfterActions(x =>
            {
                x.Participant = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Participant = null);
        }
    }
}