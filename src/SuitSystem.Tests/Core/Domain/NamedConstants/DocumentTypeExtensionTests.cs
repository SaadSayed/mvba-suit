using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.NamedConstants
{
	[UsedImplicitly]
	public class DocumentTypeExtensionTests
	{
		[TestFixture]
		public class When_asked_if_the_MarketValue_should_be_hidden
		{
			[Test][Retry(2)]
			public void Given__CitationByPosting__should_return_true()
			{
				DocumentType.CitationByPosting.HideMarketValue().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given__CitationByPublication__should_return_true()
			{
				DocumentType.CitationByPublication.HideMarketValue().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given__Citation__should_return_true()
			{
				DocumentType.Citation.HideMarketValue().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given__Petition__should_return_true()
			{
				DocumentType.Petition.HideMarketValue().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given__Plea_of_Intervention__should_return_true()
			{
				DocumentType.PleaOfIntervention.HideMarketValue().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_add_co_plaintiff_summary
		{
			private CommonCoPlaintiff _coPlaintiff;
			private DocumentType _documentType;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_coPlaintiff = new CommonCoPlaintiff
					               {
						               Id = 1,
						               Name = "CCP"
					               };
			}

			[Test][Retry(2)]
			public void Given_a_letter_document()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(letter_document_type)
				    .With(co_plaintiff_that_can_be_included_in_letter_and_shown_on_tract_and_total)
				    .Should(Return_true)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_petition_or_judgment_or_letter_document()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(citation_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total)
				    .Should(Return_false)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_petition_document_type_and_co_plaintiff_that_can_be_included_in_petition_and_shown_in_total()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(petition_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_in_total)
				    .Should(Return_false)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_petition_document_type_and_co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(petition_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total)
				    .Should(Return_true)
				    .Verify();
			}

			private void Asked_to_add_co_plaintiff_summary()
			{
				_result = _documentType.AddCoPlaintiffAmountSummary(_coPlaintiff);
			}

			private void Return_false()
			{
				_result.ShouldBeFalse();
			}

			private void Return_true()
			{
				_result.ShouldBeTrue();
			}

			private void citation_document_type()
			{
				_documentType = DocumentType.LisPendens;
			}

			private void co_plaintiff_that_can_be_included_in_letter_and_shown_on_tract_and_total()
			{
				_coPlaintiff.IncludeInLetters = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowOnTractAndTotal;
			}

			private void co_plaintiff_that_can_be_included_in_petition_and_shown_in_total()
			{
				_coPlaintiff.IncludeInPetition = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowInTotal;
			}

			private void co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total()
			{
				_coPlaintiff.IncludeInPetition = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowOnTractAndTotal;
			}

			private void letter_document_type()
			{
				_documentType = DocumentType.SuitInquiryLetter;
			}

			private void petition_document_type()
			{
				_documentType = DocumentType.Petition;
			}
		}

		[TestFixture]
		public class When_asked_to_add_co_plaintiff_summary_totals
		{
			private CommonCoPlaintiff _coPlaintiff;
			private DocumentType _documentType;
			private bool _result;

			[SetUp]
			public void BeforeEachTest()
			{
				_coPlaintiff = new CommonCoPlaintiff
					               {
						               Id = 1,
						               Name = "CCP"
					               };
			}

			[Test][Retry(2)]
			public void Given_a_letter_document()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(letter_document_type)
				    .With(co_plaintiff_that_can_be_included_in_letter_and_shown_in_total)
				    .Should(Return_true)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_non_petition_or_judgment_or_letter_document()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(citation_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total)
				    .Should(Return_false)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_letter_document()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(notice_of_trial_letter_document_type)
				    .With(co_plaintiff_that_can_be_included_in_letter_and_shown_in_total)
				    .Should(Return_true)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_petition_document_type_and_co_plaintiff_that_can_be_included_in_petition_and_shown_in_total()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(petition_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_in_total)
				    .Should(Return_true)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_petition_document_type_and_co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total()
			{
				Test.Given(_documentType)
				    .When(Asked_to_add_co_plaintiff_summary)
				    .With(petition_document_type)
				    .With(co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total)
				    .Should(Return_true)
				    .Verify();
			}

			private void Asked_to_add_co_plaintiff_summary()
			{
				_result = _documentType.AddCoPlaintiffAmountSummaryTotals(_coPlaintiff);
			}

			private void Return_false()
			{
				_result.ShouldBeFalse();
			}

			private void Return_true()
			{
				_result.ShouldBeTrue();
			}

			private void citation_document_type()
			{
				_documentType = DocumentType.MotionForDismissalCostsPaid;
			}

			private void co_plaintiff_that_can_be_included_in_letter_and_shown_in_total()
			{
				_coPlaintiff.IncludeInLetters = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowInTotal;
			}

			private void co_plaintiff_that_can_be_included_in_petition_and_shown_in_total()
			{
				_coPlaintiff.IncludeInPetition = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowInTotal;
			}

			private void co_plaintiff_that_can_be_included_in_petition_and_shown_on_tract_and_total()
			{
				_coPlaintiff.IncludeInPetition = true;
				_coPlaintiff.ScheduleDisplayType = ScheduleDisplayType.ShowOnTractAndTotal;
			}

			private void letter_document_type()
			{
				_documentType = DocumentType.SuitInquiryLetter;
			}

			private void notice_of_trial_letter_document_type()
			{
				_documentType = DocumentType.SuitNoticeOfTrialWithTaxAmountsLetter;
			}

			private void petition_document_type()
			{
				_documentType = DocumentType.Petition;
			}
		}

		[TestFixture]
		public class When_asked_to_get_document_type
		{
			private IList<CaseFee> _caseFees;
			private DocumentType _documentType;
			private DocumentType _expectedDocumentType;
			private JudgmentType _judgmentType;
			private DocumentType _result;

			[Test][Retry(2)]
			public void Given_a_citation_judgment_document_type()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Citation_DocumentType)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_judgment_document_type()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_judgment_document_type)
				    .With(Judgment_DocumentType)
				    .With(CourtCostJudgmentType)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_document_type_for_court_cost_judgment_when_no_tax_amount_letter_is_selected__should_return_the_court_cost_with_tax_amounts_document_type()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType)
				    .With(CourtCostJudgmentType)
				    .With(With_no_court_costs)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_document_type_for_court_cost_judgment_when_tax_amount_letter_is_selected__should_return_the_court_cost_with_tax_amounts_document_type()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType)
				    .With(CourtCostJudgmentType)
				    .With(With_no_court_costs)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_document_type_for_judgment()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType)
				    .With(JudgmentType)
				    .With(SuitNoticeOfTrialNoTaxAmountsLetter)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_with_amount_document_type_for_court_cost_judgment_when_no_tax_amount_letter_is_selected()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType_with_amount)
				    .With(CourtCostJudgmentType)
				    .With(With_court_costs)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_with_amount_document_type_for_court_cost_judgment_when_tax_amount_letter_is_selected()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType_with_amount)
				    .With(CourtCostJudgmentType)
				    .With(With_court_costs)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_notice_of_trial_with_amount_for_document_type_judgment()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_document_type)
				    .With(Notice_of_trial_Judgment_DocumentType_with_amount)
				    .With(JudgmentType)
				    .With(SuitNoticeOfTrialWithTaxAmountsLetter)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_judgment_type()
			{
				Test.Given(_documentType)
				    .When(Asked_to_get_judgment_document_type)
				    .With(Judgment_DocumentType)
				    .With(Null_judgment_type)
				    .Should(Return_the_right_document_type)
				    .Verify();
			}

			private void Asked_to_get_document_type()
			{
				_caseFees = _caseFees ?? new List<CaseFee>();
				_result = _documentType.GetDocumentType(_judgmentType);
			}

			private void Asked_to_get_judgment_document_type()
			{
				_result = _documentType.GetDocumentType(_judgmentType);
			}

			private void Citation_DocumentType()
			{
				_documentType = DocumentType.Citation;
				_expectedDocumentType = DocumentType.Citation;
			}

			private void CourtCostJudgmentType()
			{
				_judgmentType = SuitSystem.Core.Domain.NamedConstants.JudgmentType.CourtCostsJudgment;
			}

			private void JudgmentType()
			{
				_judgmentType = SuitSystem.Core.Domain.NamedConstants.JudgmentType.Judgment;
			}

			private void Judgment_DocumentType()
			{
				_documentType = DocumentType.Judgment;
				_expectedDocumentType = DocumentType.CourtCostsJudgment;
			}

			private void Notice_of_trial_Judgment_DocumentType()
			{
				_documentType = DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter;
			}

			private void Notice_of_trial_Judgment_DocumentType_with_amount()
			{
				_documentType = DocumentType.SuitNoticeOfTrialWithTaxAmountsLetter;
			}

			private void Null_judgment_type()
			{
				_judgmentType = null;
				_expectedDocumentType = DocumentType.Judgment;
			}

			private void Return_the_right_document_type()
			{
				_result.ShouldBeEqualTo(_expectedDocumentType);
			}

			private void SuitNoticeOfTrialNoTaxAmountsLetter()
			{
				_expectedDocumentType = DocumentType.SuitNoticeOfTrialNoTaxAmountsLetter;
			}

			private void SuitNoticeOfTrialWithTaxAmountsLetter()
			{
				_expectedDocumentType = DocumentType.SuitNoticeOfTrialWithTaxAmountsLetter;
			}

			private void With_court_costs()
			{
				_caseFees = new List<CaseFee>
					            {
						            new CaseFee
							            {
								            Type = SuitCaseFeeType.CourtCosts,
								            Description = SuitCaseFeeType.CourtCosts.DefaultDescription,
								            Amount = 10.0m
							            }
					            };
				_expectedDocumentType = DocumentType.SuitNoticeOfTrialCourtCostsWithAmountsLetter;
			}

			private void With_no_court_costs()
			{
				_caseFees = new List<CaseFee>();
				_expectedDocumentType = DocumentType.SuitNoticeOfTrialCourtCostsWithAmountsLetter;
			}
		}

		[TestFixture]
		public class When_asked_to_include_intervenor_taxes
		{
			private DocumentType _documentType;
			private bool _result;

			[Test][Retry(2)]
			public void Given_a_document_type_with_judgment_tax_record_source()
			{
				Test.Given(_documentType)
				    .When(Asked_to_include_intervenor_taxes)
				    .With(judgment_tax_record_source)
				    .Should(Return_true)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_a_document_type_with_tract_tax_record_source()
			{
				Test.Given(_documentType)
				    .When(Asked_to_include_intervenor_taxes)
				    .With(tract_tax_record_source)
				    .Should(Return_false)
				    .Verify();
			}

			private void Asked_to_include_intervenor_taxes()
			{
				_result = _documentType.IncludeIntervenorTaxes();
			}

			private void Return_false()
			{
				_result.ShouldBeFalse();
			}

			private void Return_true()
			{
				_result.ShouldBeTrue();
			}

			private void judgment_tax_record_source()
			{
				_documentType = DocumentType.Judgment;
			}

			private void tract_tax_record_source()
			{
				_documentType = DocumentType.Petition;
			}
		}
	}
}