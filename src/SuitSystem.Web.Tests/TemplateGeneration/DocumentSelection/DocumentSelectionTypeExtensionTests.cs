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
	public class DocumentSelectionTypeExtensionTests
	{
		[TestFixture]
		public class When_asked_to_get_order_of_sale_tracts_for_page_referred_by_case : SubcutaneousIntegrationTestBase
		{
			private IEnumerable<Tract> _actual;
			private Case _case;
			private DocumentSelectionType _documentSelectionType;
			private IRepository _repository;
			private Sale _sale;
		    private IMediator _mediator;

		    protected override void Before_Each_Test()
			{
				_documentSelectionType = DocumentSelectionType.Case;
				_repository = Subcutaneous.Wrappers.Subcutaneous.Repository;
				_mediator = IoCUtility.GetInstance<IMediator>();
				_case = new Case
				{
					ControlNumber = "C1234"
				};
                _repository.Save(_case);
                var tract1 = new Tract
                {
                    AccountType = PropertyAccountType.Personal
                };
                var tract2 = new Tract
                {
                    AccountType = PropertyAccountType.Real,
                    Inactive = true
                };
                _case.Tracts.Add(tract1);
                _repository.Save(tract1);
                _case.Tracts.Add(tract2);
                _repository.Save(tract2);
                _repository.Save(_case);

                _sale = new Sale
                {
                    SaleDate = new DateTime(2012, 1, 2),
                    SaleType = SaleType.CatalogOnly
                };
                _repository.Save(_sale);
                var saleTract1 = new SaleTract
				{
					Tract = tract1,
					Status = TractSaleStatus.BidInTrust
				};
                _repository.Save(saleTract1);
                _sale.Tracts.Add(saleTract1);
				var saleTract2 = new SaleTract
				{
					Tract = tract2,
					Status = TractSaleStatus.BidInTrust
				};
                _repository.Save(saleTract2);
                _sale.Tracts.Add(saleTract2);
				_sale.AddCase(_case);
				_repository.Save(_sale);

			}

			[Test][Retry(2)]
			public void Should_get_active_tracts()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.Should(Get_active_tracts)
					.Verify();
			}

			private void Asked_to_get_order_of_sale_tracts()
			{
				_actual = _documentSelectionType.GetOrderOfSaleTracts(_mediator, _case.Id, false, DocumentSelectionReferrerType.Case);
			}

			private void Get_active_tracts()
			{
				_actual.ForEach(x => (!x.Inactive).ShouldBeTrue());
			}
		}

		[TestFixture]
		public class When_asked_to_get_order_of_sale_tracts_for_page_referred_by_sale : SubcutaneousIntegrationTestBase
		{
			private IEnumerable<Tract> _actual;
			private DocumentSelectionType _documentSelectionType;
			private bool _includeWithdrawnTracts;
			private IRepository _repository;
			private Sale _sale;
			private Sale _sale2;
		    private IMediator _mediator;

		    protected override void Before_Each_Test()
			{
				_documentSelectionType = DocumentSelectionType.Sale;
				_repository = Subcutaneous.Wrappers.Subcutaneous.Repository;
				_mediator = IoCUtility.GetInstance<IMediator>();

				var case1 = new Case
					{
						ControlNumber = "C1234"
					};
                _repository.Save(case1);
                var tract1 = new Tract
                {
                    AccountType = PropertyAccountType.Personal
                };
                case1.Tracts.Add(tract1);
                _repository.Save(tract1);

				var case2 = new Case
					{
						ControlNumber = "C2345"
					};
				_repository.Save(case2);
                var tract2 = new Tract
                {
                    AccountType = PropertyAccountType.Real
                };
                case2.Tracts.Add(tract2);
                _repository.Save(tract2);

                _sale = new Sale
					{
						SaleDate = new DateTime(2012, 1, 2),
						SaleType = SaleType.CatalogOnly
					};
                _repository.Save(_sale);
                var saleTract1 = new SaleTract
					{
						Tract = tract1,
						Status = TractSaleStatus.BidInTrust
					};
                _repository.Save(saleTract1);
                _sale.Tracts.Add(saleTract1);
				var saleTract2 = new SaleTract
					{
						Tract = tract2,
						Status = TractSaleStatus.BidInTrust
					};
                _repository.Save(saleTract2);
                _sale.Tracts.Add(saleTract2);
				_repository.Save(_sale);

				_sale2 = new Sale
					{
						SaleDate = new DateTime(2012, 5, 2),
						SaleType = SaleType.CatalogOnly
					};
                _repository.Save(_sale2);
                var saleTract3 = new SaleTract
					{
						Tract = tract1
					};
                _repository.Save(saleTract3);
                _sale2.Tracts.Add(saleTract3);
				var saleTract4 = new SaleTract
					{
						Tract = tract2
					};
                _repository.Save(saleTract4);
                _sale2.Tracts.Add(saleTract4);
				_repository.Save(_sale2);
			}

			[Test][Retry(2)]
			public void Should_not_get_personal_property_accounts()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.With(() => _includeWithdrawnTracts = true)
					.Should(Get_active_tracts)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_get_re_sale_tracts()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.With(() => _includeWithdrawnTracts = true)
					.Should(Not_get_resale_tracts)
					.Verify();
			}

			private void Asked_to_get_order_of_sale_tracts()
			{
				_actual = _documentSelectionType.GetOrderOfSaleTracts(_mediator, _sale2.Id, _includeWithdrawnTracts);
			}

			private void Get_active_tracts()
			{
				_actual.ForEach(x => (!x.Inactive).ShouldBeTrue());
			}

			private void Not_get_resale_tracts()
			{
				_actual.ForEach(x => x.IsReSale().ShouldBeFalse());
			}
		}

		[TestFixture]
		public class When_asked_to_get_sale_tracts_for_page_referred_by_case : SubcutaneousIntegrationTestBase
		{
			private IEnumerable<Tract> _actual;
			private Case _case;
			private DocumentSelectionType _documentSelectionType;
			private IRepository _repository;
			private Sale _sale;
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				_documentSelectionType = DocumentSelectionType.Case;
				_repository = Subcutaneous.Wrappers.Subcutaneous.Repository;
				_mediator = IoCUtility.GetInstance<IMediator>();
                _case = new Case
                {
                    ControlNumber = "C1234"
                };
                _repository.Save(_case);
                var tract1 = new Tract
					{
						AccountType = PropertyAccountType.Personal
					};
                _case.Tracts.Add(tract1);
                _repository.Save(tract1);
                var tract2 = new Tract
					{
						AccountType = PropertyAccountType.Real
					};
                _case.Tracts.Add(tract2);
                _repository.Save(tract2);
                _repository.Save(_case);

                _sale = new Sale
                {
                    SaleDate = new DateTime(2012, 1, 2),
                    SaleType = SaleType.CatalogOnly
                };
                _repository.Save(_sale);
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
						Status = TractSaleStatus.Withdrawn
					};
				_sale.Tracts.Add(saleTract2);
                _repository.Save(saleTract2);
                _sale.AddCase(_case);
				_repository.Save(_sale);
			}

			[Test][Retry(2)]
			public void Should_get_empty_list()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.Should(Get_empty_list)
					.Verify();
			}

			private void Asked_to_get_order_of_sale_tracts()
			{
				_actual = _documentSelectionType.GetSaleTracts(_mediator, _case.Id, false);
			}

			private void Get_empty_list()
			{
				_actual.Any().ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_to_get_sale_tracts_for_page_referred_by_sale : SubcutaneousIntegrationTestBase
		{
			private IEnumerable<Tract> _actual;
			private DocumentSelectionType _documentSelectionType;
			private bool _includeWithdrawnTracts;
			private IRepository _repository;
			private Sale _sale;
			private IMediator _mediator;

			protected override void Before_Each_Test()
			{
				_documentSelectionType = DocumentSelectionType.Sale;
				_repository = Subcutaneous.Wrappers.Subcutaneous.Repository;
				_mediator = IoCUtility.GetInstance<IMediator>();

                var case1 = new Case
                {
                    ControlNumber = "C1234"
                };
                _repository.Save(case1);
                var tract1 = new Tract
					{
						AccountType = PropertyAccountType.Personal
					};
                case1.Tracts.Add(tract1);
                _repository.Save(tract1);

				var case2 = new Case
					{
						ControlNumber = "C2345"
					};
                _repository.Save(case2);
                var tract2 = new Tract
                {
                    AccountType = PropertyAccountType.Real
                };
                case2.Tracts.Add(tract2);
                _repository.Save(tract2);

                _sale = new Sale
					{
						SaleDate = new DateTime(2012, 1, 2),
						SaleType = SaleType.CatalogOnly
					};
                _repository.Save(_sale);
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
						Status = TractSaleStatus.Withdrawn
					};
				_sale.Tracts.Add(saleTract2);
                _repository.Save(saleTract2);
                _repository.Save(_sale);
			}

			[Test][Retry(2)]
			public void Should_include_withdrawn_tracts()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.With(() => _includeWithdrawnTracts = true)
					.Should(Include_withdrawn_tracts)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include_withdrawn_tracts()
			{
				Test.Given(_documentSelectionType)
					.When(Asked_to_get_order_of_sale_tracts)
					.With(() => _includeWithdrawnTracts = false)
					.Should(Not_include_withdrawn_tracts)
					.Verify();
			}

			private void Asked_to_get_order_of_sale_tracts()
			{
				_actual = _documentSelectionType.GetSaleTracts(_mediator, _sale.Id, _includeWithdrawnTracts);
			}

			private void Include_withdrawn_tracts()
			{
				_actual.SelectMany(x => x.SaleTracts).Any(saleTract => saleTract.Status == TractSaleStatus.Withdrawn).ShouldBeTrue();
			}

			private void Not_include_withdrawn_tracts()
			{
				_actual.SelectMany(x => x.SaleTracts).Any(saleTract => saleTract.Status == TractSaleStatus.Withdrawn).ShouldBeFalse();
			}
		}
	}
}