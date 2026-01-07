using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class CaseConverterTests
	{
		[TestFixture]
		public class When_asked_to_convert_a_Business_Case
		{
			private Case _case;

			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Should_return_a_Case_with_DefendantStyling_populated()
			{
				const string defendantStyling = "Defendant Styling";
				_case.DefendantStyling = defendantStyling;
				var result = ConvertToCaseModelForTemplates.Convert(_case, DocumentType.Petition);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.DefendantStyling.ShouldBeEqualTo(defendantStyling);
			}

			[Test][Retry(2)]
			public void Should_return_a_Case_with_PlaintiffStyling_populated()
			{
				const string plaintiffStyling = "Plaintiff Styling";
				_case.PlaintiffStyling = plaintiffStyling;
				var result = ConvertToCaseModelForTemplates.Convert(_case, DocumentType.Petition);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.PlaintiffStyling.ShouldBeEqualTo(plaintiffStyling);
			}

			[Test][Retry(2)]
			public void Should_return_a_Case_with_Title_Research_Fees_populated()
			{
				const decimal titleResearchFee = 10m;

				_case.CaseFees.Add(new CaseFee
					{
						Type = SuitCaseFeeType.TitleResearchFee,
						Description = SuitCaseFeesCost.TitleResearchFee.Description,
						Amount = titleResearchFee
					});
				var result = ConvertToCaseModelForTemplates.Convert(_case, DocumentType.Petition);
				result.Item2.IsValid.ShouldBeTrue();
				result.Item1.TitleResearchFees.ShouldBeEqualTo(titleResearchFee);
			}
		}
	}
}