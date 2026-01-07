using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
    public interface IHaveCitationHistory
    {
        IList<Citation> CitationHistory { get; }
    }
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class Defendant : DomainEntity<Defendant>, IDisplayOrder, ICanBeDismissed, ICanSetCase, IHaveCitationHistory
    {
        [CanBeNull]
		private IList<Answer> _answers;
        [CanBeNull]
        private IList<Citation> _citationHistory;
		private bool _inActive;
        [CanBeNull]
        private IPersistentList<Answer> _wrappedAnswers;
        [CanBeNull]
        private IPersistentList<Citation> _wrappedCitationHistory;

        [CanBeNull]
        [NaturalKey]
		[TrimmedValueMaxLength(DefendantMap.AliasMaxLength)]
		public virtual string Alias { get; set; }

		public virtual IList<Answer> Answers => (_wrappedAnswers ?? (_wrappedAnswers = _answers.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_answers = _answers ?? new List<Answer>());

        [CanBeNull]
        public virtual State BusinessState { get; set; }

        [CanBeNull]
        public virtual BusinessStatus BusinessStatus { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Capacity Capacity { get; set; } = null; // not null in db

		public virtual IList<Citation> CitationHistory => (_wrappedCitationHistory ?? (_wrappedCitationHistory = SetupBeforeAndAfterActions(_citationHistory)))
			.SetInternalList(_citationHistory = _citationHistory ?? new List<Citation>());

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitDefendantType DefendantType { get; set; } = null; // not null in db

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.GivenNameMaxLength)]
		public virtual string GivenName { get; set; }

		public virtual bool HasBeenDismissed => Inactive || Case.Inactive;

		public virtual bool HasMailingAddress => !(MailingAddress?.Street is null);

		public virtual bool HasServiceAddress => !(ServiceAddress?.Street is null);

        [CanBeNull]
        [NaturalKey]
		[TrimmedValueMaxLength(DefendantMap.InformationMaxLength)]
		public virtual string Information { get; set; }

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.LienReferenceMaxLength)]
		public virtual string LienReference { get; set; }

		[CanBeNull]
		public virtual AddressWithCountry MailingAddress { get; set; }

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.MiddleNameMaxLength)]
		public virtual string MiddleName { get; set; }

		[NaturalKey]
		[RequiresNonNullValueForPersistence]
		[TrimmedValueMaxLength(DefendantMap.NameMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string Name { get; set; } = null; // not null in db

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.NameSuffixMaxLength)]
		public virtual string NameSuffix { get; set; }

        [CanBeNull]
        public virtual Phone Phone { get; set; }

        [CanBeNull]
        public virtual SecretaryOfStateType SecretaryOfStateType { get; set; }

		[CanBeNull]
		[NaturalKey]
		public virtual AddressWithCountryAndCounty ServiceAddress { get; set; }

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.ServicePartyMaxLength)]
		public virtual string ServiceParty { get; set; }

        [CanBeNull]
        public virtual ServicePartyType ServicePartyType { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual ServiceType ServiceType { get; set; } = null; // not null in db

        [CanBeNull]
		[TrimmedValueMaxLength(DefendantMap.SpecialInstructionsMaxLength)]
		public virtual string SpecialInstructions { get; set; }

        [CanBeNull]
        [TrimmedValueMaxLength(DefendantMap.SurnameMaxLength)]
		public virtual string Surname { get; set; }


		public virtual IEnumerable<Tract> GetLinkedTracts()
		{
            if (Case is null)
            {
                yield break; // defendant not added to case yet or removed from case
            }
			foreach (var tract in Case.ActiveTracts)
			{
				if (tract.Defendants.Contains(this))
				{
					yield return tract;
				}
			}
		}

		public virtual void LinkTract(Tract tract)
		{
			tract.Defendants.Add(this);
		}

		public virtual void UnlinkTract(Tract tract)
		{
			tract.Defendants.Remove(this);
		}

		public virtual void UnlinkAllTracts()
		{
			foreach (var tract in GetLinkedTracts())
			{
				UnlinkTract(tract);
			}
		}

		public virtual bool Inactive
		{
			get => _inActive;
			set
			{
				if (value)
				{
					UnlinkAllTracts();
				}
				_inActive = value;
			}
		}

		[NaturalKey]
        [RequiresNonNullValueForPersistence]
        // [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Case Case { get; set; } = null; // not null in db

		public virtual int DisplayOrderNumber { get; set; }

        [CanBeNull]
		[TrimmedValueMaxLength(DefendantMap.ServiceEmailMaxLength)]
		public virtual string ServiceEmail { get; set; }

		public virtual AddressWithCountryAndCounty GetNonNullServiceAddress()
		{
			return ServiceAddress ?? new AddressWithCountryAndCounty();
		}

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetDefendant
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.Defendant = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.Defendant = null);
		}

        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}