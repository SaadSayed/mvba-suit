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

namespace SuitSystem.Core.Domain
{
	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class County : KeyEntity<County>, ICourtSpecificFormattingRequirements
	{
#pragma warning disable 0649
		[UsedImplicitly]
        [CanBeNull]
		private IList<Clerk> _clerks;
#pragma warning restore 0649
        [CanBeNull]
        private IList<Jurisdiction> _collectableJurisdictions;
        [CanBeNull]
        private IPersistentList<Jurisdiction> _wrappedCollectableJurisdictions;
        [CanBeNull]
        private IList<StateCourt> _courts;
        [CanBeNull]
        private IPersistentList<StateCourt> _wrappedCourts;
#pragma warning disable 0649
		[UsedImplicitly]
        [CanBeNull]
        private IList<Newspaper> _newspapers;
#pragma warning restore 0649

        [CanBeNull]
        private IPersistentList<Clerk> _wrappedClerks;
        [CanBeNull]
        private IPersistentList<Newspaper> _wrappedNewspapers;
        [CanBeNull]
        private IList<SchoolDistrict> _schoolDistricts;
        [CanBeNull]
        private IPersistentList<SchoolDistrict> _wrappedSchoolDistricts;
        [CanBeNull]
        private IList<EFileTexasConfiguration> _eFileTexasConfigurations;
        [CanBeNull]
        private IList<EFileTexasPartyTypeConfiguration> _eFileTexasPartyTypeConfigurations;
        [CanBeNull]
        private IList<EFileTexasFilingCodeConfiguration> _eFileTexasFilingCodeConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasConfiguration> _wrappedEFileTexasConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasPartyTypeConfiguration> _wrappedEFileTexasPartyTypeConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasFilingCodeConfiguration> _wrappedEFileTexasFilingCodeConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasDamageAmountTypeConfiguration> _wrappedEFileTexasDamageAmountTypeConfigurations;
        [CanBeNull]
        private IList<EFileTexasDamageAmountTypeConfiguration> _eFileTexasDamageAmountTypeConfigurations;

		[NotNull]
		public virtual IList<Clerk> Clerks => (_wrappedClerks ?? (_wrappedClerks = SetupBeforeAndAfterActions(_clerks)))
			.SetInternalList(_clerks = _clerks ?? new List<Clerk>());

		[NotNull]
		public virtual IList<Jurisdiction> CollectableJurisdictions => (_wrappedCollectableJurisdictions ?? (_wrappedCollectableJurisdictions = _collectableJurisdictions.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_collectableJurisdictions = _collectableJurisdictions ?? new List<Jurisdiction>());

		public virtual bool ClerkHandlesCiteByPost { get; set; }
		[TrimmedValueMaxLength(CountyMap.CountySeatMaxLength)]
        [CanBeNull]
		public virtual string CountySeat { get; set; }
        [NotNull]
		public virtual string DisplayCountyNumber => CountyNumber == 0 ? "" : CountyNumber.ToString("000");

		[NotNull]
		public virtual IList<StateCourt> Courts => (_wrappedCourts ?? (_wrappedCourts = _courts.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_courts = _courts ?? new List<StateCourt>());

        [CanBeNull]
		public virtual USAttorney UsAttorney { get; set; }

        [NaturalKey]
        [TrimmedValueMaxLength(CountyMap.NameMaxLength)]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        public virtual string Name { get; set; } = ""; // not null in the db

		public virtual bool EFilingEnabled { get; set; }
		public virtual bool EFilingLinkEnabled { get; set; }

		[NotNull]
		public virtual IList<Newspaper> Newspapers => (_wrappedNewspapers ?? (_wrappedNewspapers = SetupBeforeAndAfterActions(_newspapers)))
			.SetInternalList(_newspapers = _newspapers ?? new List<Newspaper>());

		[NotNull]
		public virtual IList<SchoolDistrict> SchoolDistricts
		{
			get
			{
				return (_wrappedSchoolDistricts ?? (_wrappedSchoolDistricts = SetupBeforeAndAfterActions(_schoolDistricts)))
					.SetInternalList(_schoolDistricts = _schoolDistricts ?? new List<SchoolDistrict>())
					.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCulture));
			}
		}

        [CanBeNull]
		public virtual ServiceOfficer ServiceOfficer { get; set; }
		[TrimmedValueMaxLength(CountyMap.TaxMasterNameMaxLength)]
        [CanBeNull]
		public virtual string TaxMasterName { get; set; }
		[TrimmedValueMaxLength(CountyMap.TaxMasterTitleMaxLength)]
        [CanBeNull]
		public virtual string TaxMasterTitle { get; set; }
		public virtual int CountyNumber { get; set; }
        [CanBeNull]
		public virtual ServiceOfficer SalesOfficer { get; set; }

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetCounty
		{
			return value.SetupBeforeAndAfterActions(x =>
            {
                x.County = this;
                return true;
            }, x => x.County = null);
		}

        [NotNull]
		public virtual IList<EFileTexasConfiguration> EFileTexasConfigurations => (_wrappedEFileTexasConfigurations ?? (_wrappedEFileTexasConfigurations = SetupBeforeAndAfterActions(_eFileTexasConfigurations)))
			.SetInternalList(_eFileTexasConfigurations = _eFileTexasConfigurations ?? new List<EFileTexasConfiguration>());

        [NotNull]
        public virtual IList<EFileTexasFilingCodeConfiguration> EFileTexasFilingCodeConfigurations => (_wrappedEFileTexasFilingCodeConfigurations ?? (_wrappedEFileTexasFilingCodeConfigurations = SetupBeforeAndAfterActions(_eFileTexasFilingCodeConfigurations)))
			.SetInternalList(_eFileTexasFilingCodeConfigurations = _eFileTexasFilingCodeConfigurations ?? new List<EFileTexasFilingCodeConfiguration>());

        [NotNull]
        public virtual IList<EFileTexasPartyTypeConfiguration> EFileTexasPartyTypeConfigurations => (_wrappedEFileTexasPartyTypeConfigurations ?? (_wrappedEFileTexasPartyTypeConfigurations = SetupBeforeAndAfterActions(_eFileTexasPartyTypeConfigurations)))
			.SetInternalList(_eFileTexasPartyTypeConfigurations = _eFileTexasPartyTypeConfigurations ?? new List<EFileTexasPartyTypeConfiguration>());

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasCourt
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.Court).ToNonNull(); }
		}

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasCaseCategory
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.CaseCategory).ToNonNull(); }
		}

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasFilerType
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.FilerType).ToNonNull(); }
		}

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasSuitCaseType
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.SuitCaseType).ToNonNull(); }
		}

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasTaxWarrantCaseType
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType).ToNonNull(); }
		}

        [NotNull]
        public virtual EFileTexasConfiguration EFileTexasRemedyType
		{
			get { return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Initial && x.StateCourt is null && x.ConfigurationType == EFileTexasConfigurationType.RemedyType).ToNonNull(); }
		}

        [NotNull]
        public virtual IList<EFileTexasDamageAmountTypeConfiguration> EFileTexasDamageAmountTypeConfigurations => (_wrappedEFileTexasDamageAmountTypeConfigurations ?? (_wrappedEFileTexasDamageAmountTypeConfigurations = SetupBeforeAndAfterActions(_eFileTexasDamageAmountTypeConfigurations)))
			.SetInternalList(_eFileTexasDamageAmountTypeConfigurations = _eFileTexasDamageAmountTypeConfigurations ?? new List<EFileTexasDamageAmountTypeConfiguration>());
		public virtual bool RemovePunctuationForCauseNumberSearch { get; set; }
		public virtual bool CapitalizePartyNamesAndAddressesWhenFiling { get; set; }
		public virtual bool RemovePunctuationFromPartyNamesAndAddressesWhenFiling { get; set; }

        [NotNull]
        public static string CreateKey([NotNull] string name)
        {
            return name.Replace(" ", "");
        }

        public virtual int NumberOfCitations { get; set; }
		public virtual bool OutOfCountyPostage { get; set; }
		public virtual bool CertifiedMailInStatePostage { get; set; }
		public virtual bool CertifiedMailOutOfStatePostage { get; set; }
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual EFilingApi EFilingApi { get; set; } = null; // not null in the db

        [NotNull]
		public override string Key { get => CreateKey(Name);
			set { } }

        [JsonIgnore]
        public virtual bool SavedToRavenDb { get; set; }
    }
}