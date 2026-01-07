using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class CaseDetailsConverterTests
	{
		[TestFixture]
		public class When_asked_to_Convert
		{
			private Case _case;
			private CaseDetailsModelForTemplates _expectedResult;
			private CaseDetailsModelForTemplates _result;

			private void Asked_to_get_case_details()
			{
				_result = ConvertToCaseDetailsModelForTemplates.Convert(_case, SettingLocationType.IndividualCourt, "", CourtType.District, null);
			}
			
			[Test][Retry(2)]
			public void Given_case()
			{
				Test.Given(_case)
					.When(Asked_to_get_case_details)
					.With(Valid_jurisdiction)
					.Should(Map_the_values)
					.Verify();
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<CaseDetailsModelForTemplates>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void Valid_jurisdiction()
			{
				var filingCounty = new County
					{
						Id = 1,
						Name = "Anderson"
					};
				filingCounty.Clerks.Add(new Clerk
					{
						Id = 11,
						Name = "CC",
						ClerkType = ClerkType.CountyClerk,
						Phone = new Phone
							{
								Number = "7890123"
							},
						Address = new Address
							{
								Street = "123 Street"
							}
					});

				_case = new Case
					{
						Id = 1,
						CauseNumber = "C1234",
						FilingCounty = filingCounty,
						FilingCourt = new StateCourt
							{
								CourtNumber = "12"
							},
						PlaintiffStyling = "PS",
						DefendantStyling = "DS"
					};

				_expectedResult = new CaseDetailsModelForTemplates
					{
						PlaintiffStyling = _case.PlaintiffStyling,
						DefendantStyling = _case.DefendantStyling,
						CauseNumber = _case.CauseNumber,
// ReSharper disable once PossibleNullReferenceException
						Court = _case.FilingCourt.GetCourtDescription(),
// ReSharper disable once PossibleNullReferenceException
						FilingCounty = _case.FilingCounty.Name,
						TrialCourt = _case.FilingCourt.GetCourtDescription()
					};
			}
		}
	}
}