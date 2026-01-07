using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TitleStylingTemplateDataConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Business_Case_to_a_TitleStylingTemplateData
		{
			private const string CauseNumber = "aspodk";
			private const string CourtNumber = "127";
			private static readonly County FilingCounty = new County
				{
					Name = "Williamson"
				};
			private Case _case;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
					{
						FilingCounty = FilingCounty,
						FilingCourt = new StateCourt()
					};
			}

			[Test][Retry(2)]
			public void Should_return_with_CauseNumber_populated()
			{
				_case.CauseNumber = CauseNumber;
				var result = Convert();
				result.CauseNumber.ShouldBeEqualTo(CauseNumber);
			}

			[Test][Retry(2)]
			public void Should_return_with_CountyName_populated()
			{
                // ReSharper disable once PossibleNullReferenceException
                _case.FilingCounty.Name = FilingCounty.Name;
				var result = Convert();
				result.CountyName.ShouldBeEqualTo(FilingCounty.Name);
			}

			[Test][Retry(2)]
			public void Should_return_with_CourtNumber_populated()
			{
                // ReSharper disable once PossibleNullReferenceException
                _case.FilingCourt.CourtNumber = CourtNumber;
				var result = Convert();
				result.CourtNumber.ShouldBeEqualTo(CourtNumber);
			}

			[Test][Retry(2)]
			public void Should_return_with_DefendantStyling_populated()
			{
				const string defendantStyling = "aspodk";
				_case.DefendantStyling = defendantStyling;
				var result = Convert();
				result.DefendantStyling.ShouldBeEqualTo(defendantStyling);
			}

			[Test][Retry(2)]
			public void Should_return_with_IsInCountyCourtAtLaw_set_to_false_if_the_court_is_not_of_type_county_court_at_law()
			{
				_case.FilingCourtType = CourtType.District;
				var result = Convert();
				result.IsInCountyCourtAtLaw.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_IsInCountyCourtAtLaw_set_to_true_if_the_court_is_of_type_county_court_at_law()
			{
				_case.FilingCourtType = CourtType.CountyCourtAtLaw;
				var result = Convert();
				result.IsInCountyCourtAtLaw.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_with_IsInDistrictCourt_set_to_false_if_the_court_is_not_of_type_district()
			{
				_case.FilingCourtType = CourtType.CountyCourtAtLaw;
				var result = Convert();
				result.IsInDistrictCourt.ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_with_IsInDistrictCourt_set_to_true_if_the_court_is_of_type_district()
			{
				_case.FilingCourtType = CourtType.District;
				var result = Convert();
				result.IsInDistrictCourt.ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_with_PlaintiffStyling_populated()
			{
				const string plaintiffStyling = "aspodk";
				_case.PlaintiffStyling = plaintiffStyling;
				var result = Convert();
				result.PlaintiffStyling.ShouldBeEqualTo(plaintiffStyling);
			}

			private TitleStylingTemplateData Convert()
			{
				return ConvertToTitleStylingTemplateData.Convert(_case);
			}
		}
	}
}