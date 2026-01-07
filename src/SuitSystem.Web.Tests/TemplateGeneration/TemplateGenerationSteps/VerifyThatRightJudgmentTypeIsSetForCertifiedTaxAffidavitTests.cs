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
	public class VerifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavitTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit _verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit = new VerifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit();
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.CertifiedTaxAffidavit,
						Case = new Case
							{
								Id = 1
							}
					};
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_an_active_case_with_court_cost_judgment_type()
			{
				Test.Given(_verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_court_cost_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Given_an_active_case_with_take_nothing_judgment_type()
			{
				Test.Given(_verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_take_nothing_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_active_case_with_suit_judgment_type()
			{
				Test.Given(_verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_suit_judgment_type)
					.Should(Return_empty_notification)
					.Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit.Execute(_templateData, _selectedData);
			}

			private void Return_empty_notification()
			{
				_notification.Result.IsValid.ShouldBeTrue();
			}

			private void Return_error_notification()
			{
				_notification.Result.IsValid.ShouldBeFalse();
			}

			private void With_suit_judgment_type()
			{
				_selectedData.Case.JudgmentType = JudgmentType.Judgment;
			}

			private void With_court_cost_judgment_type()
			{
				_selectedData.Case.JudgmentType = JudgmentType.CourtCostsJudgment;
			}

			private void With_take_nothing_judgment_type()
			{
				_selectedData.Case.JudgmentType = JudgmentType.TakeNothingJudgment;
			}
		}
	}
}