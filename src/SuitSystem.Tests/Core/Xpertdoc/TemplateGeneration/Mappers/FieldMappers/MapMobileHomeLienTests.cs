using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers.FieldMappers
{
	[UsedImplicitly]
	public class MapMobileHomeLienTests
	{
		[TestFixture]
		public class When_asked_to_map : IntegrationTestBase
		{
			private Target _target;
			private TemplateData _templateData;
			private SelectedData _selectedData;
			private MapMobileHomeLien _mapper;
			private int _year;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_target = new Target();
				_templateData = new TemplateData
				{
					TaxCalculationMonth = new Month(1, "January"),
					TaxCalculationYear = 2016
				};
				_selectedData = new SelectedData
				{
					Case = new Case(),
					Defendants = new List<Defendant>()
				};
				_mapper = IoCUtility.GetInstance<MapMobileHomeLien>();
				_year = 2015;
			}

			[Test][Retry(2)]
			public void Given_the_case_does_not_have_a_mobile_home_lien_type__should_set_HasMobileHomeLien_to_False()
			{
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeFalse();
				_target.MobileHomeYearsDue.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_the_case_only_has_a_mobile_home_lien_in_an_inactive_Tract__should_set_HasMobileHomeLien_to_False()
			{
				var tract = new Tract
				{
					Id = 1,
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly,
					Inactive = true
				};
				var tractPropertyAccount = CreateTractPropertyAccount("abc123", true, 2015);
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_selectedData.Case.Tracts.Add(tract);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_only_has_a_mobile_home_lien_in_an_inactive_PropertyAccount__should_set_HasMobileHomeLien_to_False()
			{
				var tract = new Tract
				{
					Id = 1,
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				var tractPropertyAccount = CreateTractPropertyAccount("abc123", true, 2015);
				tractPropertyAccount.Inactive = true;
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_selectedData.Case.Tracts.Add(tract);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_the_case_has_a_mobile_home_lien_in_1_property_account__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue()
			{
				var tract = new Tract
				{
					Id = 1,
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				var tractPropertyAccount = CreateTractPropertyAccount("abc123", true, _year);
				tract.TractPropertyAccounts.Add(tractPropertyAccount);
				_selectedData.Case.Tracts.Add(tract);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo(_year.ToString());
			}

			[Test][Retry(2)]
			public void Given_the_case_has_a_mobile_home_liens_in_2_property_accounts_with_same_year__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue()
			{
				var tract = new Tract
				{
					Id = 1,
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};

				tract.TractPropertyAccounts.Add(CreateTractPropertyAccount("abc123", true, _year));
				tract.TractPropertyAccounts.Add(CreateTractPropertyAccount("dsg212", true, _year));

				_selectedData.Case.Tracts.Add(tract);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo(_year.ToString());
			}

			[Test][Retry(2)]
			public void Given_the_case_has_a_mobile_home_lien_in_1_property_account_and_non_mobile_home_in_another_property_account_with_different_year__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue_with_mobile_home_years_only()
			{
				var tract = new Tract
				{
					Id = 1,
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};

				tract.TractPropertyAccounts.Add(CreateTractPropertyAccount("abc123", true, _year));
				tract.TractPropertyAccounts.Add(CreateTractPropertyAccount("dsg212", false, 2014));

				_selectedData.Case.Tracts.Add(tract);
				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo(_year.ToString());
			}

			[Test][Retry(2)]
			public void Given_the_case_has_mobile_home_liens_in_2_property_accounts_with_consecutive_tax_years__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue_with_both_mobile_home_years()
			{
				var tract1 = new Tract
				{
					Id = 1,
					AccountNumber = "abc123",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract1.TractPropertyAccounts.Add(CreateTractPropertyAccount("abc123", true, _year));
				_selectedData.Case.Tracts.Add(tract1);

				var tract2 = new Tract
				{
					Id = 2,
					AccountNumber = "dsg212",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract2.TractPropertyAccounts.Add(CreateTractPropertyAccount("dsg212", true, 2014));
				_selectedData.Case.Tracts.Add(tract2);

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo("2014 and " + _year);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_mobile_home_liens_in_2_property_accounts_with_nonconsecutive_tax_years__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue_with_both_mobile_home_years()
			{
				var tract1 = new Tract
				{
					Id = 1,
					AccountNumber = "abc123",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract1.TractPropertyAccounts.Add(CreateTractPropertyAccount("abc123", true, _year));
				_selectedData.Case.Tracts.Add(tract1);

				var tract2 = new Tract
				{
					Id = 2,
					AccountNumber = "dsg212",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract2.TractPropertyAccounts.Add(CreateTractPropertyAccount("dsg212", true, 2013));
				_selectedData.Case.Tracts.Add(tract2);

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo("2013 and " + _year);
			}

			[Test][Retry(2)]
			public void Given_the_case_has_mobile_home_liens_in_3_property_accounts__should_set_HasMobileHomeLien_to_True_and_populate_MobileHomeYearsDue_with_mobile_home_years()
			{
				var tract1 = new Tract
				{
					Id = 1,
					AccountNumber = "abc123",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract1.TractPropertyAccounts.Add(CreateTractPropertyAccount("abc123", true, _year));
				_selectedData.Case.Tracts.Add(tract1);

				var tract2 = new Tract
				{
					Id = 2,
					AccountNumber = "dsg212",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract2.TractPropertyAccounts.Add(CreateTractPropertyAccount("dsg212", true, 2013));
				_selectedData.Case.Tracts.Add(tract2);

				var tract3 = new Tract
				{
					Id = 3,
					AccountNumber = "pod412",
					MobileHomeLienType = MobileHomeLienType.MobileHomeOnly
				};
				tract3.TractPropertyAccounts.Add(CreateTractPropertyAccount("pod412", true, 2014));
				_selectedData.Case.Tracts.Add(tract3);

				_mapper.MapTo(_target, _templateData, _selectedData);
				_target.HasMobileHomeLien.ShouldBeTrue();
				_target.MobileHomeYearsDue.ShouldBeEqualTo("2013, 2014 and " + _year);
			}

			private static TractPropertyAccount CreateTractPropertyAccount(string accountNumber, bool isMobileHome, int taxYear)
			{
				var tractPropertyAccount = new TractPropertyAccount
				{
					AccountNumber = accountNumber
				};

				var jurisdiction = NewTestObject.Jurisdiction();
				Repository.Save(jurisdiction);
				var subjurisdiction = NewTestObject.Subjurisdiction();
				subjurisdiction.Jurisdiction = jurisdiction;
				Repository.Save(subjurisdiction);

				var tractTaxRecord = new TractTaxRecord
				{
					Subjurisdiction = subjurisdiction,
					IsMobileHome = isMobileHome,
					TaxYear = taxYear,
					BaseTax = taxYear / 10m,
					DelinquencyDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear)
				};
				tractPropertyAccount.TractTaxRecords.Add(tractTaxRecord);
				return tractPropertyAccount;
			}
		}

		public class Target : IHaveMobileHomeLien
		{
			public bool HasMobileHomeLien { get; set; }
			public string MobileHomeYearsDue { get; set; }
			public decimal MobileHomeTotalDue { get; set; }
		}
	}
}