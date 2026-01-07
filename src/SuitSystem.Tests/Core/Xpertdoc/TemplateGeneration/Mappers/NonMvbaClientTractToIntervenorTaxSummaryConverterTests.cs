using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

using Party = SuitSystem.Core.Domain.Party;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class NonMvbaClientTractToIntervenorTaxSummaryConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_intervenor_taxes
		{
			private ConvertToTaxRecordSummaryModelForTemplates _converter;
			private PlaintiffTaxRecordSummaryModelForTemplates _expectedResult;
			private PlaintiffTaxRecordSummaryModelForTemplates _result;
			private NonMvbaClientTract _source;

			[SetUp]
			public void BeforeEachTest()
			{
				_converter = new ConvertToTaxRecordSummaryModelForTemplates();
			}

			[Test][Retry(2)]
			public void Given_Non_Mvba_Client_Taxes_for_a_tract()
			{
				Test.Given(_converter)
					.When(Asked_to_convert_intervenor_taxes)
					.With(Non_Mvba_Client_Taxes)
					.Should(Map_the_values)
					.Verify();
			}

			private void Asked_to_convert_intervenor_taxes()
			{
				_result = ConvertToTaxRecordSummaryModelForTemplates.Convert(_source);
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<PlaintiffTaxRecordSummaryModelForTemplates>();
				var mapResult = mapperTester.Verify(_result, _expectedResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void Non_Mvba_Client_Taxes()
			{
				_source = new NonMvbaClientTract
					{
						Party = new Party
							{
								Name = "P1"
							},
						TaxYear = "2002-2004",
						TotalDue = 12.5m
					};

				_expectedResult = new PlaintiffTaxRecordSummaryModelForTemplates
					{
						Name = _source.Party.Name,
						TotalAmountDue = _source.TotalDue,
						TotalNextAmountDue = _source.TotalDue,
						YearsDue = _source.TaxYear
					};
			}
		}
	}
}