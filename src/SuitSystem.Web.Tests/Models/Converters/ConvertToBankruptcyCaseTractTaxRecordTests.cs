using System;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToBankruptcyCaseTractTaxRecordTests
	{
		[TestFixture]
		public class When_asked_to_convert_BankruptcyTaxRecordModel_to_BankruptcyTaxRecord : SubcutaneousIntegrationTestBase
		{
			private const decimal BaseTax = 10.0m;
			private const bool Estimated = true;
			private const int TaxYear = 2005;
			private ConvertToBankruptcyCaseTractTaxRecord _converter;
			private DateTime _delinquencyDate;
			private BankruptcyTaxRecord _expectedResult;
			private BankruptcyTaxRecord _result;
			private TaxRecordAngularModel _source;
			private Subjurisdiction _subjurisdiction;
			private BankruptcyPropertyAccount _bankruptcyProperty;
			private Jurisdiction _jurisdiction;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_delinquencyDate = DateTimeExtensions.GetDelinquencyDate(2005);
                var repository = IoCUtility.GetInstance<IRepository>();
				_jurisdiction = new Jurisdiction
				{
					BaseTaxType = BaseTaxType.Total,
					JurisdictionCode = "L002"
				};
                repository.Save(_jurisdiction);

                _subjurisdiction = new Subjurisdiction
                {
                    SubjurisdictionCode = "f00",
                    ContractSortName = "Foo",
                    Jurisdiction = _jurisdiction,
                    ContractStatus = ContractStatus.Active,
                    ContractShortName = "SN-Foo",
                    ContractLongName = "LN-Foo",
                    SuitName = "SuN-Foo",
                    SubjurisdictionType = SubjurisdictionType.Other
                };
                repository.Save(_subjurisdiction);
                _jurisdiction.Subjurisdictions.Add(_subjurisdiction);

                var bankruptcyCase = new BankruptcyCase();
                repository.Save(bankruptcyCase);

                var bankruptcyTract = new BankruptcyTract
                {
                    BankruptcyCase = bankruptcyCase
                };
                repository.Save(bankruptcyTract);

				_bankruptcyProperty = new BankruptcyPropertyAccount
				{
					Jurisdiction = _jurisdiction,
                    BankruptcyTract = bankruptcyTract
				};
                repository.Save(_bankruptcyProperty);

				_converter = IoCUtility.GetInstance<ConvertToBankruptcyCaseTractTaxRecord>();
			}

			[Test][Retry(2)]
			public void Given_a_TractTaxRecord()
			{
				Test.Given(_converter)
					.When(convert_is_called)
					.With(a_new_BankruptcyTaxRecord)
					.Should(map_the_values)
					.Verify();
			}

			private void a_new_BankruptcyTaxRecord()
			{
				_source = new TaxRecordAngularModel
					{
						TaxYear = TaxYear,
						BaseTax = BaseTax,
						SubjurisdictionId = _subjurisdiction.Id,
						DelinquencyDate = _delinquencyDate,
						IsEstimate = Estimated
					};
			}

			private void convert_is_called()
			{
				_result = ConvertToBankruptcyCaseTractTaxRecord.Convert(_source.SubjurisdictionId, _source.TaxYear, _source.BaseTax, _source.DelinquencyDate, _source.IsEstimate, _bankruptcyProperty, IoCUtility.GetInstance<IMediator>().GetSubjurisdictionCache());
			}

			private void map_the_values()
			{
				_expectedResult = new BankruptcyTaxRecord
					{
						BaseTax = BaseTax,
						DelinquencyDate = _delinquencyDate,
						Subjurisdiction = _subjurisdiction,
						TaxYear = TaxYear,
						IsEstimate = Estimated,
						CancelIndicator = CancelIndicatorType.No,
						PaidIndicator = PaidIndicatorType.No,
						BankruptcyPropertyAccount = _result.BankruptcyPropertyAccount
					};

				var mapperTester = new MappingTester<BankruptcyTaxRecord>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}
	}
}