using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseTractPropertyAccountTests
	{
		[TestFixture]
		public class When_asked_to_convert_enterprise_property_account_to_tract_property_account : SubcutaneousIntegrationTestBase
		{
			private EnterprisePropertyAccount _enterprisePropertyAccount;
			private PopulateSuitTractPropertyAccount _converter;
			private TractPropertyAccount _expected;
			private TractPropertyAccount _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<PopulateSuitTractPropertyAccount>();
			}

			[Test][Retry(2)]
			public void Given_batch_property_account()
			{
				Test.Given(_converter)
					.When(Asked_to_get_tract_property_account)
					.With(A_valid_enterprise_property_account)
					.Should(Map_the_values)
					.Verify();
			}

			private void A_valid_enterprise_property_account()
			{
				var jurisdiction = new Jurisdiction
				{
					JurisdictionCode = "L75",
					ContractSortName = "J",
                    ContractLongName = "J L75",
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero,
                    EntityType = JurisdictionEntityType.AppraisalDistrict,
                    County = TestObjects.AnyCounty
                };
				var subjurisdiction = new Subjurisdiction
				{
					SubjurisdictionCode = "A11",
					ContractSortName = "A11"
				};
				jurisdiction.Subjurisdictions.Add(subjurisdiction);
				var mediator = IoCUtility.GetInstance<IMediator>();
				var notification = mediator.SaveToSqlServer(jurisdiction);
				notification.IsSuccess().ShouldBeTrue();
				_enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					JurisdictionKey = jurisdiction.Key,
					AccountNumber = "A00001",
					MvbaOwner = new Owner
					{
						Name = "Joe Bob"
					},
					LegalDescription = "Route 6 Box 9",
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							TaxYear = 2011,
							SubjurisdictionKey = subjurisdiction.Key
						}
					}
				};
				_enterprisePropertyAccount.SetSitusAddress(new Address
				{
					City = "Round Rock",
                    State = State.Texas.Key
				}, InformationSource.TaxOffice);

				_expected = NewTestObject.TractPropertyAccount
					(
						x => x.AccountNumber = _enterprisePropertyAccount.AccountNumber,
						x => x.AssessedName = _enterprisePropertyAccount.OwnerName,
						x => x.Id = 0,
						x => x.LegalDescription = _enterprisePropertyAccount.LegalDescription,
						x => x.SitusAddress = new SuitSystem.Core.Domain.Address
						{
							City = "Round Rock",
                            State = State.Texas
						},
						x => x.Jurisdiction = jurisdiction,
						x => x.AccountType = PropertyAccountType.Real,
						x => x.EnterprisePropertyAccountId = _enterprisePropertyAccount.EnterprisePropertyAccountId
					);

				_expected.TractTaxRecords.Add(NewTestObject.TractTaxRecord());
			}

			private void Asked_to_get_tract_property_account()
            {
                _result = new TractPropertyAccount();
				var alert = _converter.Populate(_enterprisePropertyAccount, _result);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<TractPropertyAccount>();
				var result = mapperTester.Verify(_result, _expected);
				result.IsValid.ShouldBeTrue(result.ToString());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_NewTractPropertyAccountModel_to_TractPropertyAccount : SubcutaneousIntegrationTestBase
		{
			private PopulateSuitTractPropertyAccount _converter;
			private TractPropertyAccount _expectedConvertResult;
			private Jurisdiction _jurisdiction;
			private TractPropertyAccount _result;
			private CreateSuitPropertyAccountAngular.Request _source;
			private Tract _tract;
			private IMediator _mediator;

			[Test][Retry(2)]
			public void Given_a_new_TractPropertyAccount_not_imported_from_batch_property_account()
			{
                _tract = new Tract
				{
					DisplayOrderNumber = 2
				};
                IoCUtility.GetInstance<IRepository>().Save(_tract);

                _source = new CreateSuitPropertyAccountAngular.Request
                {
                    AccountNumber = "Account Number",
                    GeoNumber = "Geo Number",
                    TractId = _tract.Id.ToString(),
                    PropertyType =
                    {
                        SelectedValue = new SelectedValueWithKey { Key = PropertyAccountType.Real.Key }
                    }
                };
				_jurisdiction = new Jurisdiction
                {
					ContractSortName = "CSN",
                    ContractLongName = "CSN L004",
					JurisdictionCode = "L004",
					TaxCalcRoundingType = TaxCalcRoundingType.AwayFromZero,
                    EntityType = JurisdictionEntityType.AppraisalDistrict,
                    County = TestObjects.AnyCounty
                };
				_mediator = IoCUtility.GetInstance<IMediator>();
				var alert = _mediator.SaveToSqlServer(_jurisdiction);
				if (!alert.IsSuccess())
				{
					Assert.Fail(alert.Text);
				}
				_converter = IoCUtility.GetInstance<PopulateSuitTractPropertyAccount>();

				_source.Jurisdiction = new DropDownListRequestModelHavingSelectedValueWithKey
				{
					SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetSelectedValueWithKey(_jurisdiction)
				};
				var @default = ((PropertyAccountType)null).OrDefault();
				_expectedConvertResult = new TractPropertyAccount
				{
					AccountNumber = _source.AccountNumber,
					GeoNumber = _source.GeoNumber,
					Jurisdiction = _jurisdiction,
					Tract = _tract,
					AccountType = @default
				};

                _result = new TractPropertyAccount
                {
                    Tract = _tract
                };
                alert = _converter.Populate(_source, _result);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }

				var mapperTester = new MappingTester<TractPropertyAccount>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_TractPropertyAccountModel_to_TractPropertyAccount : SubcutaneousIntegrationTestBase
		{
			private PopulateSuitTractPropertyAccount _converter;
			private TractPropertyAccount _expectedConvertResult;
			private Jurisdiction _jurisdiction;
			private TractPropertyAccount _result;
			private UpdateSuitPropertyAccountAngular.Request _source;
			private Tract _tract;

			[Test][Retry(2)]
			public void Given_an_existing_TractPropertyAccount()
			{

                var @default = ((PropertyAccountType)null).OrDefault();
                _expectedConvertResult = new TractPropertyAccount
				{
					AccountNumber = "Account Number",
					GeoNumber = "Geo Number",
					Jurisdiction = _jurisdiction,
					Tract = _tract,
                    AccountType = @default
                };
                Repository.Save(_expectedConvertResult);

                _source.Id = _expectedConvertResult.Id.ToString();
                _source.PropertyType.SelectedValue = new SelectedValueWithKey { Key = PropertyAccountType.Real.Key };
                Repository.Save(_expectedConvertResult);

                _result = new TractPropertyAccount
                {
                    Tract = _tract,
                    Id = _expectedConvertResult.Id,
                    AccountType = @default
                };

                _converter.Populate(_source, _result);

				var mapperTester = new MappingTester<TractPropertyAccount>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			protected override void Before_Each_Test()
			{
				_source = new UpdateSuitPropertyAccountAngular.Request
                {
					          AccountNumber = " Account Number ",
					          GeoNumber = "Geo Number",
					          Jurisdiction = new DropDownListRequestModelHavingSelectedValueWithKey()
				          };

				_tract = new Tract
				         {
					         DisplayOrderNumber = 2
				         };
				Repository.Save(_tract);

				_jurisdiction =TestObjects.AnyJurisdiction;
				_source.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetSelectedValueWithKey(_jurisdiction);

				_converter = IoCUtility.GetInstance<PopulateSuitTractPropertyAccount>();
			}
		}
	}
}