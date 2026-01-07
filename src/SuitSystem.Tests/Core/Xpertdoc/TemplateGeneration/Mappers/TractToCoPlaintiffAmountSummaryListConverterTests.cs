using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Model;

using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Xpertdoc.TemplateGeneration.Mappers
{
	[UsedImplicitly]
	public class TractToCoPlaintiffAmountSummaryListConverterTests
	{
		[TestFixture]
		public class When_asked_to_get_coPlaintiff_amount_summaries_for_all_the_tracts_in_a_case
		{
			private CommonCoPlaintiff _commonCoPlaintiff;
			private ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList _converter;
			private IList<CoPlaintiffTaxRecordSummaryModelForTemplates> _result;
			private TractCoPlaintiffAmount _tractCoPlaintiffAmount;
			private List<Tract> _tracts;

			[SetUp]
			public void BeforeEachTest()
			{
				_converter = new ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList();
			}

			[Test][Retry(2)]
			public void Given_a_tract()
			{
				Test.Given(_converter)
					.When(Asked_to_get_coPlaintiff_amount_summaries_for_all_the_tracts_in_a_case)
					.With(All_the_tracts_in_a_case)
					.Should(Return_a_list_of_amount_summaries_for_al_the_tracts)
					.Verify();
			}

			private void All_the_tracts_in_a_case()
			{
				var tract = new Tract
					{
						Id = 1,
						AccountNumber = "A1"
					};

				_commonCoPlaintiff = new CommonCoPlaintiff
					{
						Id = 1,
						Name = "CCP",
						IncludeInPetition = true,
						ScheduleDisplayType = ScheduleDisplayType.ShowOnTractAndTotal
					};
				var tractCoPlaintiff = new TractCoPlaintiff
					{
						Id = 2,
						CommonCoPlaintiff = _commonCoPlaintiff
					};
				var commonCoPlaintiffAmountType = new CommonCoPlaintiffAmountType
					{
						Id = 3,
						CommonCoPlaintiff = _commonCoPlaintiff,
						Description = "Desc"
					};

				_tractCoPlaintiffAmount = new TractCoPlaintiffAmount
					{
						Id = 2,
						CommonCoPlaintiffAmountType = commonCoPlaintiffAmountType,
						BaseAmount = 1.0m,
						CurrentTotalDue = 1.0m,
						NextTotalDue = 2.0m,
						Year = 2011
					};
				tractCoPlaintiff.TractCoPlaintiffAmounts.Add(_tractCoPlaintiffAmount);
				tract.TractCoPlaintiffs.Add(tractCoPlaintiff);

				_tracts = new List<Tract>
					{
						tract
					};
			}

			private void Asked_to_get_coPlaintiff_amount_summaries_for_all_the_tracts_in_a_case()
			{
				_result = _converter.ConvertWithoutGrouping(_tracts, DocumentType.Petition);
			}

			private void Return_a_list_of_amount_summaries_for_al_the_tracts()
			{
				_result.Count.ShouldBeEqualTo(1);
				_result.First().Name.ShouldBeEqualTo(_commonCoPlaintiff.Name);
				_result.First().TotalAmountDue.ShouldBeEqualTo(_tractCoPlaintiffAmount.CurrentTotalDue);
				_result.First().TotalNextAmountDue.ShouldBeEqualTo(_tractCoPlaintiffAmount.NextTotalDue);
				_result.First().YearsDue.ShouldBeEqualTo(_tractCoPlaintiffAmount.Year.ToString());
			}
		}
	}
}