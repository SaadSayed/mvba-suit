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
	public class VerifyThatJudgmentTypeIsSetTests
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifyThatJudgmentTypeIsSet _verifyThatJudgmentTypeIsSet;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifyThatJudgmentTypeIsSet = new VerifyThatJudgmentTypeIsSet();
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
			public void Given_an_active_case_with_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsSet)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_judgment_type)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_active_case_with_no_judgment_type()
			{
				Test.Given(_verifyThatJudgmentTypeIsSet)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(With_no_judgment_type)
					.Should(Return_error_notification)
					.Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifyThatJudgmentTypeIsSet.Execute(_templateData, _selectedData);
			}

			private void Return_empty_notification()
			{
				_notification.Result.IsValid.ShouldBeTrue();
			}

			private void Return_error_notification()
			{
				_notification.Result.IsValid.ShouldBeFalse();
			}

			private void With_judgment_type()
			{
				_selectedData.Case.JudgmentType = JudgmentType.Judgment;
			}

			private static void With_no_judgment_type()
			{
			}
		}
	}
}