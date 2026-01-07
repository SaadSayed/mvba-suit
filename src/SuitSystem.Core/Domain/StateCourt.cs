using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Domain
{
	[DomainEntityUIDescription("State Court")]
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
	public class StateCourt : DomainEntity<StateCourt>, ICanBeInactive
// ReSharper restore ClassWithVirtualMembersNeverInherited.Global
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public const string OtherLocationDescription = "Other location";
		public const int OtherLocationId = -10;
        [CanBeNull]
		private IList<County> _counties;
        [CanBeNull]
        private IList<EFileTexasConfiguration> _eFileTexasConfigurations;
        [CanBeNull]
        private IList<EFileTexasPartyTypeConfiguration> _eFileTexasPartyTypeConfigurations;
        [CanBeNull]
        private IList<EFileTexasFilingCodeConfiguration> _eFileTexasFilingCodeConfigurations;
        [CanBeNull]
        private IPersistentList<County> _wrappedCounties;
        [CanBeNull]
        private IPersistentList<EFileTexasConfiguration> _wrappedEFileTexasConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasPartyTypeConfiguration> _wrappedEFileTexasPartyTypeConfigurations;
        [CanBeNull]
        private IPersistentList<EFileTexasFilingCodeConfiguration> _wrappedEFileTexasFilingCodeConfigurations;

        [NotNull]
		public virtual IList<County> Counties => 
			(_wrappedCounties ?? (_wrappedCounties = _counties.SetupManyToManyBeforeAndAfterActions()))
			.SetInternalList(_counties = _counties ?? new List<County>())
			.Sort((x,y)=>string.Compare(x.Name, y.Name, StringComparison.CurrentCulture));

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(StateCourtMap.CourtNumberMaxLength)]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual string CourtNumber { get; set; } = null; // not null in the db

        public virtual bool ShouldShowOnNonCourtListOrEditPage()
        {
            return IsCountyCourtAtLaw || CourtNumber != "0";
        }

        [NaturalKey]
        [RequiresNonNullValueForPersistence]
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public virtual CourtType CourtType { get; set; } = null; // not null in the db

// ReSharper disable MemberCanBeProtected.Global
		public virtual bool IsCountyCourtAtLaw
// ReSharper restore MemberCanBeProtected.Global
			=> CourtType == CourtType.CountyCourtAtLaw;

		public virtual bool IsDistrictCourt => CourtType == CourtType.District;
		// ReSharper disable once UnusedAutoPropertyAccessor.Global

        [CanBeNull]
		public virtual County UpdateCounty { get; set; }

        [CanBeNull]
		public virtual EFileTexasConfiguration EFileTexasCaseCategory(County county)
		{
			return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && x.ConfigurationType == EFileTexasConfigurationType.CaseCategory).ToNonNull();
		}

        [CanBeNull]
        public virtual EFileTexasConfiguration EFileTexasFilerType(County county)
		{
			return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && x.ConfigurationType == EFileTexasConfigurationType.FilerType).ToNonNull();
		}

        [NotNull]
		public virtual IEnumerable<EFileTexasConfiguration> EFileTexasCaseTypes(County county)
		{
			return EFileTexasConfigurations.Where(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && (x.ConfigurationType == EFileTexasConfigurationType.SuitCaseType || x.ConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType));
		}

        [CanBeNull]
        public virtual EFileTexasConfiguration EFileTexasSuitCaseType(County county)
		{
			return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && x.ConfigurationType == EFileTexasConfigurationType.SuitCaseType).ToNonNull();
		}

        [CanBeNull]
        public virtual EFileTexasConfiguration EFileTexasTaxWarrantCaseType(County county)
		{
			return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && x.ConfigurationType == EFileTexasConfigurationType.TaxWarrantCaseType).ToNonNull();
		}

        [CanBeNull]
        public virtual EFileTexasConfiguration EFileTexasCourt(County county)
		{
			return EFileTexasConfigurations.SingleOrDefault(x => x.FilingType == EFileTexasFilingType.Subsequent && x.County == county && x.ConfigurationType == EFileTexasConfigurationType.Court).ToNonNull();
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

		public virtual bool Inactive { get; set; }
		/// <summary>
		/// not stored, used on the Setting list page
		/// </summary>
		public virtual bool IsOtherLocation { get; set; }

        [NotNull]
		public virtual string GetCourtDescription()
		{
			if (IsOtherLocation)
			{
				return OtherLocationDescription;
			}
			var court = string.IsNullOrEmpty(CourtNumber) ? "______" : CourtNumber;
			if (IsCountyCourtAtLaw && court == "0")
			{
				return "County Court At Law";
			}
			return IsCountyCourtAtLaw
				? $"County Court At Law No. {court}"
				: $"{court} Judicial District";
		}

		private IPersistentList<T> SetupBeforeAndAfterActions<T>(IList<T> value) where T : class, ICanHaveNaturalKeys, ICanSetStateCourt
		{
			return value.SetupBeforeAndAfterActions(SetStateCourt, x => x.StateCourt = null);
		}

        private bool SetStateCourt<T>(T x)
            where T : class, ICanHaveNaturalKeys, ICanSetStateCourt
        {
            x.StateCourt = this;
            return true;
        }

        [NotNull]
        public virtual string GetCountyNames()
        {
            if (Counties.Count == 0)
            {
                return "No associated counties.";
            }
            var names = Counties.OrderBy(x => x.Name).Select(x => x.Name).ToArray().CombineAsEnglishSentence() + " ";
            return names + (Counties.Count == 1 ? "County" : "Counties");
        }
    }
}