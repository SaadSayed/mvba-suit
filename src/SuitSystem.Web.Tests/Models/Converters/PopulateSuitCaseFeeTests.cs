using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class PopulateSuitCaseFeeTests
	{
		[TestFixture]
		public class When_asked_to_convert_CaseFeeModel_to_CaseFee : SubcutaneousIntegrationTestBase
		{
			private PopulateSuitCaseFee _converter;
			private CaseFee _expectedConvertResult;
			private CaseFee _result;
			private CreateCaseFeeAngular.Request _source;

			[Test][Retry(2)]
			public void Given_a_CaseFeeModel()
			{
				Test.Given(_converter)
				    .When(Convert_is_called)
				    .With(CaseFeeModel_as_source)
				    .Should(Map_the_values)
				    .Verify();
			}

			protected override void Before_Each_Test()
			{
				_converter = IoCUtility.GetInstance<PopulateSuitCaseFee>();
			}

			private void CaseFeeModel_as_source()
			{
                _result = new CaseFee();
                var @case = new Case();
                IoCUtility.GetInstance<IRepository>().Save(@case);
                _source = new CreateCaseFeeAngular.Request
                {
                    Description = "Attorney Fees" + Environment.NewLine, 
                    CaseFeeTypeKey = GetSuitCaseFeeTypesDropDownList.GetItem(SuitCaseFeeType.CourtCosts).Key, 
                    Amount = 25.50m.ToString(), 
                    Paid = false, 
                    Payee = "Payee", 
                    CaseId = @case.Id.ToString()
                };
			}

			private void Convert_is_called()
			{
				PopulateSuitCaseFee.Populate(_source, _result);
			}

			private void Map_the_values()
			{
				_expectedConvertResult = new CaseFee
					                         {
						                         Amount = _source.Amount.GetDollarAmount(),
						                         Description = _source.Description?.Trim(),
						                         Type = SuitCaseFeeType.GetFor(_source.CaseFeeTypeKey),
						                         Payee = _source.Payee
					                         };

				var mapperTester = new MappingTester<CaseFee>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}
		}
	}
}