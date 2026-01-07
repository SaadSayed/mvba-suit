using System;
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
	public class SheriffDeedSaleEventRecordStepTests
	{
		[TestFixture]
		public class When_asked_to_execute_the_step : SubcutaneousIntegrationTestBase
		{
			private Notification _result;
			private SaleTract _saleTract;
			private SelectedData _selectedData;
			private ISheriffDeedSaleEventRecordStep _step;
			private TemplateData _templateData;
			private Sale _sale;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.SheriffsDeed,
						Case = new Case(),
						Sale = new Sale(),
						Defendants = new List<Defendant>(),
						Tracts = new List<Tract>()
					};
				_saleTract = new SaleTract
					{
						Id = 2,
						Tract = new Tract
							{
								Id = 1
							}
					};
				_step = IoCUtility.GetInstance<SheriffDeedSaleEventRecordStep>();
				_sale = new Sale
				{
					County = new County
					{
						Name = "Anderson"
					},
					SaleDate = new DateTime(2011, 12, 14),
					SaleType = SaleType.CatalogOnly
				};
				_templateData = new TemplateData
					{
						Sale = _sale
					};
			}

			[Test][Retry(2)]
			public void Given_saving_the_sale_event_record_succeeds()
			{
				Test.Verify(
					with_a_deed_tract,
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

			private void with_a_deed_tract()
			{
				_saleTract = new SaleTract
					{
						Id = 1,
						Tract = new Tract
							{
								AccountNumber = "A1234"
							},
						Status = TractSaleStatus.Sold
					};
				_sale.Tracts.Add(_saleTract);
			}
		}
	}
}