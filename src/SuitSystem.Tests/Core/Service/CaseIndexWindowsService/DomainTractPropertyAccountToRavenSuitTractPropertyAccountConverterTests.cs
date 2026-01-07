using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service.CaseIndexWindowsService
{
	[UsedImplicitly]
	public class DomainTractPropertyAccountToRavenSuitTractPropertyAccountConverterTests
	{
		[TestFixture]
		public class When_asked_to_Convert : IntegrationTestBase
		{
			private const string AccountNumber = "Bob000123";
			private const int CaseId = 6;
			private const int TractId = 9;
			private const int TractPropertyAccountId = 7;
			private ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount _converter;
			private TractPropertyAccount _input;
			private RavenSuitTractPropertyAccount _result;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount>();
			}

			[Test][Retry(2)]
			public void Given_a_populated_TractPropertyAccount()
			{
				Test.Verify(
					with_a_populated_TractPropertyAccount,
					when_asked_to_Convert,
					should_return_a_fully_populated_object
					);
			}

			[Test][Retry(2)]
			public void Given_a_populated_TractPropertyAccount_with_a_Tract_without_a_Case()
			{
				// happens if the Tract is being deleted
				Test.Verify(
					with_a_populated_TractPropertyAccount,
					without_a_Tract_Case,
					when_asked_to_Convert,
					should_return_a_fully_populated_object
					);
			}

			[Test][Retry(2)]
			public void Given_a_populated_TractPropertyAccount_without_a_Tract()
			{
				// happens if the TractPropertyAccount is being deleted
				Test.Verify(
					with_a_populated_TractPropertyAccount,
					without_a_Tract,
					when_asked_to_Convert,
					should_return_a_fully_populated_object
					);
			}

			private void should_return_a_fully_populated_object()
			{
				var expected = new RavenSuitTractPropertyAccount
				               {
					               AccountNumber = AccountNumber,
//					               AlphaNumericAccountNumberWithoutLeadingAlphaZeros = AlphaNumericAccountNumberWithoutLeadingAlphaZeros,
					               PropertyAccountId = TractPropertyAccountId,
								   TaxRecords = Array.Empty<RavenSuitTractTaxRecord>(),
								   JudgmentTaxRecords = Array.Empty<RavenSuitJudgmentTaxRecord>(),
								   EnterprisePropertyAccountId = _result.EnterprisePropertyAccountId,
								   JurisdictionKey = _result.JurisdictionKey
				               };
				var result = new MappingTester<RavenSuitTractPropertyAccount>()
					.Verify(_result, expected);
				result.IsValid.ShouldBeTrue(result.ToString);
			}

			private void when_asked_to_Convert()
			{
				_result = _converter.Convert(_input);
			}

			private void with_a_populated_TractPropertyAccount()
			{
				_input = NewTestObject.TractPropertyAccount
					(
						x => x.Tract = NewTestObject.Tract
							(
								y => y.Case = NewTestObject.Case
									(
										z => z.Id = CaseId
									),
								y => y.Id = TractId
							),
						x => x.Id = TractPropertyAccountId,
						x => x.AccountNumber = AccountNumber
					);
			}

			private void without_a_Tract()
			{
				_input.Tract = null;
			}

			private void without_a_Tract_Case()
			{
				_input.Tract.Case = null;
			}
		}
	}
}