using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class CitationRecordStepTests
	{
		[TestFixture]
		public class When_asked_to_execute_the_step : SubcutaneousIntegrationTestBase
		{
			private IMediator _mediator;
			private DocumentGenerationStepResult _result;
			private CitationRecordStep _step;
			private TemplateData _templateData;
			private SelectedData _selectedData;

			protected override void Before_Each_Test()
			{
				_selectedData = new SelectedData
				{
					DocumentType = DocumentType.Citation,
					Case = new Case(),
					Tracts = new List<Tract>()
				};
				_mediator = IoCUtility.GetInstance<IMediator>();
				var messageRepository = IoCUtility.GetInstance<IRavenDbMessageRepository>();
				_step = new CitationRecordStep(_mediator, messageRepository);
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_no_defendants_selected_for_citations()
			{
				_selectedData.Defendants = new List<Defendant>();
				_result = _step.Execute(_templateData, _selectedData);
				_result.Result.IsValid.ShouldBeTrue(() => _result.ToString());
			}
		}
	}
}