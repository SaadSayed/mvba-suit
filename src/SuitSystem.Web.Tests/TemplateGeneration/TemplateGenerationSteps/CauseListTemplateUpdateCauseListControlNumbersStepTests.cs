using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class CauseListTemplateUpdateCauseListControlNumbersStepTests 
    {
		[TestFixture]
		public class When_asked_to_execute_the_step : SubcutaneousIntegrationTestBase
        {
			private List<Case> _cases;
			private DocumentType _documentType;
			private Notification _result;
			private IUpdateCauseListControlNumberStep _step;
			private TemplateData _templateData;

            protected override void Before_Each_Test()
            {
				_documentType = DocumentType.CauseList;
				_step = IoCUtility.GetInstance<IUpdateCauseListControlNumberStep>();
				_cases = new List<Case>
					{
						new Case
							{
								Id = 1
							},
						new Case
							{
								Id = 2
							}
					};
				_templateData = new TemplateData
					{
						CauseListControlNumber = "ABC123"
					};
			}

			[Test][Retry(2)]
			public void Should_set_the_CauseListControlNumber_on_all_cases_in_the_template_data()
			{
				Test.Verify(
					when_asked_to_execute_the_step,
					should_return_a_valid_notification,
					should_set_the_CauseListControlNumber_on_all_cases_in_the_template_data
					);
			}

			private void should_return_a_valid_notification()
			{
				_result.IsValid.ShouldBeTrue(() => _result.ToString());
			}

			private void should_set_the_CauseListControlNumber_on_all_cases_in_the_template_data()
			{
				foreach (var @case in _cases)
				{
					@case.CauseListControlNumber.ShouldBeEqualTo(_templateData.CauseListControlNumber);
				}
			}

			private void when_asked_to_execute_the_step()
			{
				_result = _step.Execute(_documentType, _templateData, _cases);
			}
		}
	}
}