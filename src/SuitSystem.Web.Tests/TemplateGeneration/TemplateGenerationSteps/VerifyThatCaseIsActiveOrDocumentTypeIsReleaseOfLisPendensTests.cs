using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendensTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens _verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens = new VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens();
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
			public void Given_an_active_case_and_document_other_than_Release_of_lis_pendens()
			{
				Test.Given(_verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Active_case_and_document_other_than_Release_of_lis_pendens)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_active_case_and_release_of_lis_pendens()
			{
				Test.Given(_verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Active_case_and_document_as_release_of_lis_pendens)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_inactive_case()
			{
				Test.Given(_verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Inactive_case)
					.Should(Return_error_notification)
					.Verify();
			}

			private void Active_case_and_document_as_release_of_lis_pendens()
			{
				_selectedData.DocumentType = DocumentType.ReleaseOfLisPendens;
			}

			private static void Active_case_and_document_other_than_Release_of_lis_pendens()
			{
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Execute(_templateData, _selectedData);
			}

			private void Inactive_case()
			{
				_selectedData.Case.Inactive = true;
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