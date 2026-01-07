using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("Common Defendant")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class CommonDefendant : DomainEntity<CommonDefendant>
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
        [CanBeNull]
		private AddressWithCountryAndCounty _serviceAddress;
        [CanBeNull]
        private IList<CommonDefendantFile> _commonDefendantFiles;
        [CanBeNull]
        private IPersistentList<CommonDefendantFile> _wrappedCommonDefendantFiles;

		[NaturalKey]
		[TrimmedValueMaxLength(CommonDefendantMap.AliasMaxLength)]
        [CanBeNull]
        public virtual string Alias { get; set; }
        [CanBeNull]
        public virtual State BusinessState { get; set; }
        [CanBeNull]
        public virtual BusinessStatus BusinessStatus { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual Capacity Capacity { get; set; } = null; // not null in the db
        [CanBeNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CommonServiceParty CommonServiceParty { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual SuitDefendantType DefendantType { get; set; } = null; // not null in the db
        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CommonDefendantMap.DescriptionMaxLength)]
        [NotNull]
        public virtual string Description { get; set; } = ""; // not null in the db

		[NaturalKey]
		[TrimmedValueMaxLength(CommonDefendantMap.InformationMaxLength)]
        [CanBeNull]
		public virtual string Information { get; set; }

		[TrimmedValueMaxLength(CommonDefendantMap.LienReferenceMaxLength)]
        [CanBeNull]
		public virtual string LienReference { get; set; }

        [CanBeNull]
		public virtual AddressWithCountry MailingAddress { get; set; }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(CommonDefendantMap.NameMaxLength)]
        [NotNull]
        public virtual string Name { get; set; } = ""; // not null in the db
        [CanBeNull]
		public virtual Phone Phone { get; set; }

        [CanBeNull]
		public virtual SecretaryOfStateType SecretaryOfStateType { get; set; }
		[NaturalKey]
        [CanBeNull]
		public virtual AddressWithCountryAndCounty ServiceAddress
		{
			get => _serviceAddress ?? (_serviceAddress = new AddressWithCountryAndCounty());
			set => _serviceAddress = value;
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		[TrimmedValueMaxLength(CommonDefendantMap.ServicePartyMaxLength)]
        [CanBeNull]
		public virtual string ServiceParty { get; set; }

        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual ServicePartyType ServicePartyType { get; set; } = ServicePartyType.GetDefault(); // not null in the db

        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual ServiceType ServiceType { get; set; } = ServiceType.GetDefault(); // not null in the db
		[TrimmedValueMaxLength(CommonDefendantMap.SpecialInstructionsMaxLength)]
        [CanBeNull]
		public virtual string SpecialInstructions { get; set; }

		[NotNull]
		public virtual IList<CommonDefendantFile> CommonDefendantFiles => (_wrappedCommonDefendantFiles ?? (_wrappedCommonDefendantFiles = SetupBeforeAndAfterActions(_commonDefendantFiles)))
			.SetInternalList(_commonDefendantFiles = _commonDefendantFiles ?? new List<CommonDefendantFile>());

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value)
			where T : class, ICanHaveNaturalKeys, ICanSetCommonDefendant
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.CommonDefendant = this;
                return true;
                // ReSharper disable once AssignNullToNotNullAttribute
            }, x => x.CommonDefendant = null);
		}
	}
}