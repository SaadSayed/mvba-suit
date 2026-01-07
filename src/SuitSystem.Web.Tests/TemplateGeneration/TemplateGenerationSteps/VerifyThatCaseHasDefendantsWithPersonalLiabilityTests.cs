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
	public class VerifyThatCaseHasDefendantsWithPersonalLiabilityTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private Case _case;
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatCaseHasDefendantsWithPersonalLiability _verifyThatCaseHasDefendantsWithPersonalLiability;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatCaseHasDefendantsWithPersonalLiability = new VerifyThatCaseHasDefendantsWithPersonalLiability();
				_case = new Case
					{
						Id = 1
					};
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.CourtCostsJudgment,
						Case = _case
					};
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_defendants_with_personal_liability()
			{
				Test.Given(_verifyThatCaseHasDefendantsWithPersonalLiability)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Case_with_defendants_with_personal_liability)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_defendants_with_personal_liability_and_no_judgment_type()
			{
				Test.Given(_verifyThatCaseHasDefendantsWithPersonalLiability)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Case_with_no_defendants_with_personal_liability)
					.Should(Return_error_notification)
					.Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatCaseHasDefendantsWithPersonalLiability.Execute(_templateData, _selectedData);
			}

			private void Case_with_defendants_with_personal_liability()
			{
				_selectedData.Case.Defendants.Add(new Defendant
					{
						Id = 1,
						Name = "John Doe",
						Capacity = Capacity.PersonalLiability
					});
			}

			private void Case_with_no_defendants_with_personal_liability()
			{
				_selectedData.Case.Defendants.Add(new Defendant
					{
						Id = 1,
						Name = "John Doe"
					});
			}

			private void Return_empty_notification()
			{
				_notification.Result.IsValid.ShouldBeTrue();
			}

			private void Return_error_notification()
			{
				_notification.Result.IsValid.ShouldBeFalse();
			}
		}
	}
}