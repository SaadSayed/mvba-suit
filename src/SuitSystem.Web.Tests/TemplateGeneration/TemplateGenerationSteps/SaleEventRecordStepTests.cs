using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class SaleEventRecordStepTests
	{
		[TestFixture]
		public class When_asked_to_execute_the_step : SubcutaneousIntegrationTestBase
		{
			private Notification _result;
			private SelectedData _selectedData;
			private ISaleEventRecordStep _step;
			private TemplateData _templateData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.NoticeOfSale,
						Case = new Case(),
						Defendants = new List<Defendant>(),
						Tracts = new List<Tract>(),
						Sale = new Sale()
					};
				_step = IoCUtility.GetInstance<SaleEventRecordStep>();
				_templateData = new TemplateData
                {
                    CreatedBy = TestObjects.AnyUser
                };
			}

			[Test][Retry(2)]
			public void Given_saving_the_case_event_record_succeeds()
			{
				Test.Verify(
					with_a_sale,
					when_asked_to_execute_the_step,
					should_return_a_valid_notification
					);
			}

			private void should_return_a_valid_notification()
			{
				_result.IsValid.ShouldBeTrue(() => _result.ToString());
			}

			private void when_asked_to_execute_the_step()
			{
				_result = _step.Execute(_templateData, _selectedData);
			}

			private void with_a_sale()
			{
				_templateData.Sale = new Sale
					{
						Id = 2,
						SaleType = SaleType.CatalogOnly
					};
			}
		}
	}
}