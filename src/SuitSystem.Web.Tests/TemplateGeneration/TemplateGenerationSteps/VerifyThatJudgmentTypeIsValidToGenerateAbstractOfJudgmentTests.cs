using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class VerifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgmentTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private Case _case;
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment _verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment = new VerifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment();
				_case = new Case
					{
						Id = 1
					};
				_case.Defendants.Add(new Defendant
					{
						Id = 1,
						Name = "John Doe",
						Capacity = Capacity.PersonalLiability
					});
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.Judgment,
						Case = _case
					};
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_court_costs_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_hays_filing_county)
					.With(With_case_with_court_costs_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_court_costs_judgment_type_filed_in_bastrop()
			{
				Test.Given(_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_bastrop_filing_county)
					.With(With_case_with_court_costs_judgment_type)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_case_with_no_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_suit_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_case_with_no_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_take_nothing_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_case_with_take_nothing_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment.Execute(_templateData, _selectedData);
			}

			private void Return_empty_notification()
			{
				_notification.Result.IsValid.ShouldBeTrue();
			}

			private void Return_error_notification()
			{
				_notification.Result.IsValid.ShouldBeFalse();
			}

			private void With_bastrop_filing_county()
			{
				_case.FilingCounty = new County
					{
						Id = 2,
						Name = "Bastrop"
					};
			}

			private void With_case_with_court_costs_judgment_type()
			{
				_case.JudgmentType = JudgmentType.CourtCostsJudgment;
			}
			
			private void With_case_with_take_nothing_judgment_type()
			{
				_case.JudgmentType = JudgmentType.TakeNothingJudgment;
			}

			private static void With_case_with_no_judgment_type()
			{
			}

			private void With_hays_filing_county()
			{
				_case.FilingCounty = new County
					{
						Id = 3,
						Name = "Hays"
					};
			}
		}
	}
}