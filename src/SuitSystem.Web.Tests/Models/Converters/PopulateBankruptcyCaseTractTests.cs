using System;
using System.Diagnostics;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class PopulateBankruptcyCaseTractTests
	{
		[TestFixture]
		public class When_asked_to_convert_BankruptcyTractModel_to_Tract : SubcutaneousIntegrationTestBase
		{
			private Address _address;
			private RequestUsAddressModel _addressModel;

			private PopulateBankruptcyCaseTract _converter;
			private BankruptcyTract _expectedConvertResult;
			private IHavePopulateBankruptcyTractFields _source;
            private BankruptcyTract _tract;

            [Test][Retry(2)]
			public void Given_a_BankruptcyTractModel_should_convert_it_to_a_BankruptcyTract()
			{
				Test.Given(_converter)
					.When(Convert_is_called)
					.With(BankruptcyTractModel_as_source)
					.Should(Map_the_values)
					.Verify();
			}

			private void BankruptcyTractModel_as_source()
			{
                Debug.Assert(_source.PropertyTypeKey != null, "_source.PropertyType != null");
                _expectedConvertResult = new BankruptcyTract
				                         {
					                         AccountNumber = "abc12",
					                         AssessedName = _source.AssessedName?.Trim(),
					                         LegalDescription = _source.PropertyDescription?.Trim(),
                                             AccountType = PropertyAccountType.GetFor(_source.PropertyTypeKey),
					                         SitusAddress = _address
				                         };
                _tract = new BankruptcyTract();
			}

			protected override void Before_Each_Test()
			{
				_addressModel = new RequestUsAddressModel();
				_address = new Address();

                var @case = new BankruptcyCase
                {
                    Status = BankruptcyStatusType.Pending
                };
                Subcutaneous.Wrappers.Subcutaneous.Repository.Save(@case);

                _source = new CreateBankruptcyTractReact.Request{
                    BankruptcyCaseId = @case.Id.ToString(), 
                    AccountNumber = " abc12 ",
                    AssessedName = "Charlie Brown" + Environment.NewLine,
                    PropertyDescription = "Description" + Environment.NewLine,
                    SitusAddress = _addressModel,
                    PropertyTypeKey = PropertyAccountType.Personal.Key,
                    EnterprisePropertyAccountId = null
                    };

				_converter = IoCUtility.GetInstance<PopulateBankruptcyCaseTract>();
			}

			private void Convert_is_called()
			{
				var alert = _converter.Populate(_source, _tract);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<BankruptcyTract>();
				var mapResult = mapperTester.Verify(_tract, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}

		[TestFixture]
		public class When_asked_to_convert_its_situs_Address : SubcutaneousIntegrationTestBase
		{
			private RequestUsAddressModel _addressModel;
			private PopulateBankruptcyCaseTract _converter;
			private IHavePopulateBankruptcyTractFields _tractModel;
            private BankruptcyTract _tract;

            protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<PopulateBankruptcyCaseTract>();

                _tract = new BankruptcyTract();

            }

			[Test][Retry(2)]
			public void Given_a_TractModel_that_has_a_situs_Address()
			{
				Test.Verify(
					with_a_tract_model_that_has_a_situs_address,
					when_asked_to_convert_its_situs_Address,
					should_set_the_converted_address
					);
			}

			private void should_set_the_converted_address()
			{
                // ReSharper disable PossibleNullReferenceException
                _tract.SitusAddress.State.Key.ShouldBeEqualTo(_addressModel.StateKey);
                // ReSharper restore PossibleNullReferenceException
            }

			private void when_asked_to_convert_its_situs_Address()
			{
				var alert = _converter.Populate(_tractModel, _tract);
                if (!alert.IsSuccess())
                {
                    Assert.Fail(alert.Text);
                }
            }

			private void with_a_tract_model_that_has_a_situs_address()
			{
				_addressModel = new RequestUsAddressModel
				                {
					                StateKey = State.Texas.Key
                };

                var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;

                var caseId = 0;
                Subcutaneous.Wrappers.Subcutaneous
                    .NewBankruptcy()
                    .Set(x => x.CourtState.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(bankruptcyCourt.State))
                    .Set(x => x.CourtDistrict.SelectedValue = new DropDownListItemModel(bankruptcyCourt.District, bankruptcyCourt.District))
                    .Set(x => x.CourtDivision.SelectedValue = new KeyValue(bankruptcyCourt.Division, bankruptcyCourt.Division))
                    .Set(x =>
                    {
                        var signingAttorney = TestObjects.AnyBankruptcySigningAttorney;
                        x.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
                    }).Set(x => x.CaseNumber = "089102")
                    .Save()
                    .Set(x=>caseId = x.Id.ToInt32());

                _tractModel = new CreateBankruptcyTractReact.Request
                {
                    BankruptcyCaseId = caseId.ToString(),
                    SitusAddress = _addressModel,
                    EnterprisePropertyAccountId = null,
                    AccountNumber = "a1",
                    PropertyTypeKey = PropertyAccountType.Real.Key
                };
            }
		}
	}
}