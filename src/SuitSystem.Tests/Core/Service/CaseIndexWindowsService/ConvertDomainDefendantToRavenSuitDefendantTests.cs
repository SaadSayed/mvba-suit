using System;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Tests.Core.Service.CaseIndexWindowsService
{
	[UsedImplicitly]
	public class ConvertDomainDefendantToRavenSuitDefendantTests
	{
		[TestFixture]
		public class When_asked_to_Convert : IntegrationTestBase
		{
			private const int CaseId = 6;
			private const int DefendantId = 7;
			private const string DefendantName = "Bob";
			private Defendant _input;
			private RavenSuitCaseDefendant _result;
			private ConvertDomainDefendantToRavenSuitCaseDefendant _converter;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertDomainDefendantToRavenSuitCaseDefendant>();
			}

			[Test][Retry(2)]
			public void Given_a_Defendant_without_a_Case()
			{
				// happens when the defendant is being deleted
				Test.Verify(
					with_a_populated_Defendant,
					without_a_Case,
					when_asked_to_Convert,
					should_return_a_fully_populated_object_without_case_id
					);
			}

			[Test][Retry(2)]
			public void Given_a_populated_Defendant()
			{
				Test.Verify(
					with_a_populated_Defendant,
					when_asked_to_Convert,
					should_return_a_fully_populated_object
					);
			}

			private void should_return_a_fully_populated_object_without_case_id()
			{
				var expected = new RavenSuitCaseDefendant
				               {
					               DefendantId = DefendantId,
					               Name = DefendantName,
								   DefendantDescriptionWithCapacity = DefendantName,
					               CitationHistory = Array.Empty<RavenSuitDefendantCitation>(),
                                   DefendantType = SuitDefendantType.Individual
				               };
				var result = new MappingTester<RavenSuitCaseDefendant>()
					.Verify(_result, expected);
				result.IsValid.ShouldBeTrue(result.ToString);
			}
			
			private void should_return_a_fully_populated_object()
			{
				var expected = new RavenSuitCaseDefendant
				               {
					               DefendantId = DefendantId,
								   SuitCaseId = CaseId,
					               Name = DefendantName,
								   DefendantDescriptionWithCapacity = DefendantName,
					               CitationHistory = Array.Empty<RavenSuitDefendantCitation>(),
                                   DefendantType = SuitDefendantType.Individual
                };
				var result = new MappingTester<RavenSuitCaseDefendant>()
					.Verify(_result, expected);
				result.IsValid.ShouldBeTrue(result.ToString);
			}

			private void when_asked_to_Convert()
			{
				_result = _converter.Convert(_input);
			}

			private void with_a_populated_Defendant()
			{
				_input = new Defendant
				         {
					         Case = new Case
					                {
						                Id = CaseId
					                },
					         Id = DefendantId,
					         Name = DefendantName,
                             DefendantType = SuitDefendantType.Individual
                };
			}

			private void without_a_Case()
			{
				_input.Case = null;
			}
		}
	}
}