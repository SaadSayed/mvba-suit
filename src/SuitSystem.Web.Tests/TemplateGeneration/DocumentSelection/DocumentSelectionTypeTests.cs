using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.TemplateGeneration.DocumentSelection
{
	[UsedImplicitly]
	public class DocumentSelectionTypeTests
	{
		[TestFixture]
		public class When_asked_to_get_sale_defendants : SubcutaneousIntegrationTestBase
		{
			private IEnumerable<Defendant> _actual;
			private Case _case;
			private Case _case2;
			private DocumentSelectionType _documentSelectionType;
			private IRepository _repository;
			private Sale _sale;
			private Tract _tract3;
			private SaleTract _saleTract3;
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				_documentSelectionType = DocumentSelectionType.Sale;
				_repository = Subcutaneous.Wrappers.Subcutaneous.Repository;
				_mediator = IoCUtility.GetInstance<IMediator>();

				_sale = new Sale
					{
						SaleDate = new DateTime(2012, 1, 2),
						SaleType = SaleType.CatalogOnly
                };
                _repository.Save(_sale);

                _case = new Case
					{
						ControlNumber = "C1234"
                };
                _repository.Save(_case);

                var defendant1 = new Defendant
					{
						Name = "D1",
						ServiceType = ServiceType.CitationByPosting
                };
                _case.Defendants.Add(defendant1);
                _repository.Save(defendant1);
                var defendant2 = new Defendant
					{
						Name = "D2",
						ServiceType = ServiceType.PersonalService
				};
                _case.Defendants.Add(defendant2);
                _repository.Save(defendant2);

				var tract1 = new Tract
					{
						AccountType = PropertyAccountType.Personal
                };
				tract1.Defendants.Add(defendant1);
                _case.Tracts.Add(tract1);
                _repository.Save(tract1);
                var tract2 = new Tract
					{
						AccountType = PropertyAccountType.Real
					};
				tract2.Defendants.Add(defendant2);
				_case.Tracts.Add(tract2);
                _repository.Save(tract2);

                _repository.Save(_case);

				var saleTract1 = new SaleTract
					{
						Tract = tract1,
						Status = TractSaleStatus.BidInTrust
					};
				_sale.Tracts.Add(saleTract1);
                _repository.Save(saleTract1);
                var saleTract2 = new SaleTract
					{
						Tract = tract2,
						Status = TractSaleStatus.BidInTrust
					};
				_sale.Tracts.Add(saleTract2);
                _repository.Save(saleTract2);
                _sale.AddCase(_case);
				_repository.Save(_sale);

				_case2 = new Case
					{
						ControlNumber = "C1234"
					};
                _repository.Save(_case2);

                var defendant3 = new Defendant
					{
						Name = "D3",
						ServiceType = ServiceType.PersonalService
					};
                _case2.Defendants.Add(defendant3);
                _repository.Save(defendant3);
                var defendant4 = new Defendant
					{
						Name = "D4",
						ServiceType = ServiceType.CitationByPublication
					};
				_case2.Defendants.Add(defendant4);
                _repository.Save(defendant4);

                _tract3 = new Tract
					{
						AccountType = PropertyAccountType.Personal
					};
				
				_tract3.Defendants.Add(defendant3);
				_case2.Tracts.Add(_tract3);
				_repository.Save(_tract3);
				_repository.Save(_case2);
				
				_saleTract3 = new SaleTract
					{
						Tract = _tract3,
						Status = TractSaleStatus.BidInTrust
					};
				_sale.Tracts.Add(_saleTract3);
                _repository.Save(_saleTract3);

                _sale.AddCase(_case2);
				_sale.Cases.First(x => x.Case == _case).DisplayOrderNumber = 2;
				_sale.Cases.First(x => x.Case == _case2).DisplayOrderNumber = 1;
				_repository.Save(_sale);
			}

			[Test][Retry(2)]
			public void Should_return_empty_list_if_document_selection_type_is_not_sale()
			{
				_documentSelectionType = DocumentSelectionType.Case;
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_defendants)
					.Should(Empty_defendant_list)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Should_return_defendants_that_are_not_citation_by_posting_or_publication()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_defendants)
					.Should(Not_include_defendants_that_are_not_citation_by_posting_or_publication)
					.Should(Defendant_list_in_the_sale_case_display_order_number)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Should_return_defendants_that_are_not_part_of_resale_tracts()
			{
				var sale = new Sale
					{
						SaleDate = new DateTime(2010, 2, 4),
						County = new County(),
						SaleType = SaleType.CatalogOnly
					};
                _repository.Save(sale.County);
                _repository.Save(sale);
				var saleTract = new SaleTract
					{
						Tract = _tract3,
						Sale = sale,
						Status = TractSaleStatus.SalePending
						
					};
				_repository.Save(saleTract);
				_tract3.SaleTracts.ToList().Add(saleTract);

				Test.Given(_documentSelectionType)
					.When(Asked_to_get_defendants)
					.Should(Not_include_defendants_that_are_not_citation_by_posting_or_publication)
					.Should(Defendant_list_in_the_sale_case_display_order_number)
					.Verify();
			}

			private void Asked_to_get_defendants()
			{
				_actual = _documentSelectionType.GetSaleDefendants(_mediator, _sale.Id);
			}

			private void Empty_defendant_list()
			{
				_actual.Any().ShouldBeFalse();
			}

			private void Not_include_defendants_that_are_not_citation_by_posting_or_publication()
			{
				_actual.Any(x => x.ServiceType == ServiceType.CitationByPosting || x.ServiceType == ServiceType.CitationByPublication).ShouldBeFalse();
			}
			
			private void Defendant_list_in_the_sale_case_display_order_number()
			{
				_actual.Any().ShouldBeTrue();
				_actual.Last().Case.ShouldBeEqualTo(_case);
			}
		}
	}
}