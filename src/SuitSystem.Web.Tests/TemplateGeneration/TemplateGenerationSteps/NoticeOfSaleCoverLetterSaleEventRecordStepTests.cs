using System;
using System.Collections.Generic;
using System.Linq;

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
	public class NoticeOfSaleCoverLetterSaleEventRecordStepTests
	{
		[TestFixture]
		public class When_asked_to_execute_the_step : SubcutaneousIntegrationTestBase
		{
			private Defendant _defendant;
			private Notification _result;
			private Case _saleCase;
			private SelectedData _selectedData;
			private INoticeOfSaleCoverLetterSaleEventRecordStep _step;
			private TemplateData _templateData;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.SheriffsReturn,
						Case = new Case(),
						Sale = new Sale(),
						Defendants = new List<Defendant>(),
						Tracts = new List<Tract>()
					};
				_step = IoCUtility.GetInstance<NoticeOfSaleCoverLetterSaleEventRecordStep>();
				_templateData = new TemplateData
					{
						Sale = new Sale
							{
								County = new County
									{
										Name = "Anderson"
									},
								SaleDate = new DateTime(2011, 12, 14),
								SaleType = SaleType.CatalogOnly
							},
                        CreatedBy = TestObjects.AnyUser
					};
				_saleCase = new Case
					{
						Id = 2,
						CauseNumber = "C1234"
					};
				_defendant = new Defendant
					{
						Id = 2,
						Name = "John Doe",
						Case = _saleCase
					};
				var temp = _selectedData.Defendants.ToList(); // because _selectedData.Defendants is IReadOnlyList
				temp.Add(_defendant);
				_selectedData.Defendants = temp;
			}

			[Test][Retry(2)]
			public void Given_saving_the_sale_event_record_succeeds()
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
						Id = 1,
						County = new County
							{
								Name = "Anderson"
							},
						SaleType = SaleType.CatalogOnly
					};
			}
		}
	}
}