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
	public class VerifyThatCaseHasActiveDefendantsTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatCaseHasActiveDefendants _verifyThatCaseHasActiveDefendants;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatCaseHasActiveDefendants = new VerifyThatCaseHasActiveDefendants();
				_selectedData = new SelectedData
					                {
						                DocumentType = DocumentType.Petition,
						                Case = new Case
							                       {
								                       Id = 1
							                       }
					                };
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_active_defendants__should_return_an_error_notification()
			{
				Test.Given(_verifyThatCaseHasActiveDefendants)
				    .When(Asked_to_verify_if_a_document_can_be_generated)
				    .With(Case_with_no_active_defendants)
				    .Should(Return_error_notification)
				    .Verify();
			}

			[Test][Retry(2)]
			public void Given_an_active_case_and_active_defendants__should_return_a_empty_notification()
			{
				Test.Given(_verifyThatCaseHasActiveDefendants)
				    .When(Asked_to_verify_if_a_document_can_be_generated)
				    .With(Case_with_active_defendants)
				    .Should(Return_empty_notification)
				    .Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatCaseHasActiveDefendants.Execute(_templateData, _selectedData);
			}

			private void Case_with_active_defendants()
			{
				_selectedData.Case.Defendants.Add(new Defendant
					                                  {
						                                  Id = 1,
						                                  Name = "John Doe"
					                                  });
			}

			private static void Case_with_no_active_defendants()
			{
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