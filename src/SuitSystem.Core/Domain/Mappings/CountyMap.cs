using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CountyMap : KeyEntityMap<County>
	{
		public const int CountySeatMaxLength = 255;
		public const int NameMaxLength = 255;
		public const int TaxMasterNameMaxLength = 255;
		public const int TaxMasterTitleMaxLength = 255;

		public CountyMap()
		{
			Map(x => x.ClerkHandlesCiteByPost);
			Map(x => x.CountySeat).Length(CountySeatMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.TaxMasterName).Length(TaxMasterNameMaxLength);
			Map(x => x.TaxMasterTitle).Length(TaxMasterTitleMaxLength);
			Map(x => x.CountyNumber);
			Map(x => x.EFilingEnabled);
			Map(x => x.EFilingLinkEnabled);
			Map(x => x.RemovePunctuationForCauseNumberSearch);
			Map(x => x.CapitalizePartyNamesAndAddressesWhenFiling);
			Map(x => x.RemovePunctuationFromPartyNamesAndAddressesWhenFiling);
			Map(x => x.NumberOfCitations);
			Map(x => x.OutOfCountyPostage);
			Map(x => x.CertifiedMailInStatePostage);
			Map(x => x.CertifiedMailOutOfStatePostage);
			Map(x => x.ServiceOfficer)
				.CustomType(typeof(NamedConstantUserType<ServiceOfficer>));
			Map(x => x.SalesOfficer)
				.CustomType(typeof(NamedConstantUserType<ServiceOfficer>));
			Map(x => x.EFilingApi)
				.CustomType(typeof(NamedConstantUserType<EFilingApi>));
			HasManyToMany(x => x.Courts)
				.Cascade.SaveUpdate()
				.Table("StateCourtCounty");
			HasMany(x => x.Clerks)
				.Inverse()
				.Cascade.AllDeleteOrphan();
			HasMany(x => x.Newspapers)
				.Inverse()
				.Cascade.AllDeleteOrphan();
			HasManyToMany(x => x.CollectableJurisdictions)
				.Cascade.SaveUpdate()
				.Table("JurisdictionCollectionCounties");
			References(x => x.UsAttorney).Column("FederalAttorney_id"); ;
			
			HasMany(x => x.SchoolDistricts)
				.OrderBy(nameof(SchoolDistrict.Name))
				.Inverse()
				.Cascade.AllDeleteOrphan();
			HasMany(x => x.EFileTexasConfigurations)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.EFileTexasFilingCodeConfigurations)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.EFileTexasPartyTypeConfigurations)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.EFileTexasDamageAmountTypeConfigurations)
				.Cascade.All()
				.Inverse();
		}
	}
}