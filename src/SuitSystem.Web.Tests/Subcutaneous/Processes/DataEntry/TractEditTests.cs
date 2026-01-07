using System;
using System.Diagnostics;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Suit;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class TractEditTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_edit_and_save_fully_populated_Tract()
		{
			const string accountNumber = "abc123";
			const string legalDescription = "description";
			const string assessedName = "assessed";
			const string deedReference = "reference";
			const decimal marketValue = 15484;
			var propertyType = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Real);
			const string street = "700 Jeffrey Way";
			const string city = "Round Rock";
			var state = State.Texas;
			const string zipCode = "78665";

			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.Set(x => x.AccountNumber = accountNumber)
				.Set(x => x.LegalDescription = legalDescription)
				.Set(x => x.AssessedName = assessedName)
				.Set(x => x.DeedReference = deedReference)
				.Set(x => x.MarketValue = marketValue)
				.Set(x => x.PropertyType.SelectedValue = propertyType)
				.Set(x => x.SitusAddress.Street = street)
				.Set(x => x.SitusAddress.City = city)
				.Set(x => x.SitusAddress.State = new SemanticDropDownListModel
				{
					SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                })
				.Set(x => x.SitusAddress.ZipCode = zipCode)
				.Update();

			var tract = Repository.GetAll<Tract>().Single();
			tract.AccountNumber.ShouldBeEqualTo(accountNumber);
			tract.LegalDescription.ShouldBeEqualTo(legalDescription);
			tract.AssessedName.ShouldBeEqualTo(assessedName);
			tract.DeedReference.ShouldBeEqualTo(deedReference);
			tract.MarketValue.ShouldBeEqualTo(marketValue);
			tract.AccountType.Key.ShouldBeEqualTo(propertyType.Key);
            Debug.Assert(tract.SitusAddress != null, "tract.SitusAddress != null");
            tract.SitusAddress.Street.ShouldBeEqualTo(street);
			tract.SitusAddress.City.ShouldBeEqualTo(city);
            Debug.Assert(tract.SitusAddress.State != null, "tract.SitusAddress.State != null");
            tract.SitusAddress.State.Key.ShouldBeEqualTo(state.Key);
			tract.SitusAddress.ZipCode.ShouldBeEqualTo(zipCode);

			tract.Case.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Cannot_deactivate_tract_if_the_tract_is_in_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var caseWrapper = Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

			caseWrapper
                .Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(tract.Id)
				.AddTractsToSale();

			var sale = IoCUtility.GetInstance<IMediator>().GetAllSales().Single();

			caseWrapper.EditTract(tract)
				.Dismiss(string.Format(DeactivateMultipleSuitCaseTracts.TractCannotBeDeactivatedAsItIsInSaleErrorMessage, "", sale.SearchName), false, 422);
		}

		[Test][Retry(2)]
		public void Deactivate_a_tract_if_the_case_has_been_filed()
		{
			SuitCaseTractModel3 tractModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.GetModel(x => tractModel = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToTract()
				.Dismiss();

			var tract = Repository.TryGet<Tract>(tractModel.Id.ToInt32());
            Debug.Assert(tract != null, nameof(tract) + " != null");
            tract.Inactive.ShouldBeTrue();
		}

		[Test][Retry(2)]
		public void Reactivate_a_tract()
		{
			SuitCaseTractModel3 tractModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.GetModel(x => tractModel = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToTract()
				.Dismiss()
                .Edit()
                .ReactivateTract(tractModel.Id);

			var tract = Repository.TryGet<Tract>(tractModel.Id.ToInt32());
			tract.ShouldNotBeNull();
            Debug.Assert(tract != null, nameof(tract) + " != null");
            tract.Inactive.ShouldBeFalse();
		}

		[Test][Retry(2)]
		public void Should_be_able_to_delete_a_tract_if_the_Case_has_not_been_filed()
		{
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(TestObjects.AnyJurisdiction, false))
				.Save()
				.ReturnToTract()
				.Delete();

			Repository.GetAll<Tract>().Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Should_not_be_able_to_delete_a_tract_once_the_Case_has_been_filed()
		{
			var court = TestObjects.AnyCourt;

			var accountWrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(TestObjects.AnyJurisdiction, false))
				.Save()
				.ReturnToTract();

			accountWrapper
				.ReturnToCase()
                .Edit()
				.Set(x => x.CauseNumber = "cause")
				.Set(x => x.FileDate = new DateTime(2011, 7, 27))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Update();

			accountWrapper
				.Delete(DeleteTractByIdAngular.CannotDeleteTractBecauseTheCaseHasBeenFiledMessage, false, 422);
		}

		[Test][Retry(2)]
		public void When_the_Account_Number_has_leading_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = " \t\r\nabc123";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.Set(x => x.AccountNumber = accountNumber)
				.Update();

			var tract = Repository.GetAll<Tract>().Single();
			tract.AccountNumber.ShouldBeEqualTo("abc123");
		}

		[Test][Retry(2)]
		public void When_the_Account_Number_has_trailing_whitespace__should_trim_the_whitespace()
		{
			const string accountNumber = "abc123 \t\r\n";
			Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.Set(x => x.AccountNumber = accountNumber)
				.Update();

			var tract = Repository.GetAll<Tract>().Single();
			tract.AccountNumber.ShouldBeEqualTo("abc123");
		}
	}

	[TestFixture]
	public class AddPriorSaleTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Should_add_it_to_existing_sale_if_there_are_is_a_sale_in_the_system_with_the_county_and_sale_date_and_there_are_no_current_sales_associated_with_the_tract()
		{
			var saleDate = new DateTime(2011, 11, 8);
			const string trustee = "Trustee 1";
			
			WorkingSetListItemModel workingSetModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var suit = Wrappers.Subcutaneous
				.NewSaleWorkingSet(saleDate, county)
				.GetModel(x => workingSetModel = x)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save();

			var tract = suit
                .ReturnToCase()
                .NewTract()
				.Save();

			suit
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet();

			tract
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee)
				.SavePriorSale();

			var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
			sales.Count.ShouldBeEqualTo(1);

			var sale = sales.First();
			sale.SaleDate.ShouldBeEqualTo(saleDate);
			sale.County.ShouldBeEqualTo(county);
			sale.Tracts.Count.ShouldBeEqualTo(1);
			sale.Tracts.First().Status.ShouldBeEqualTo(TractSaleStatus.BidInTrust);
		}

		[Test][Retry(2)]
		public void Should_create_a_new_sale_if_there_are_no_sales_in_the_system_with_the_county_and_sale_date_and_there_are_no_current_sales_associated_with_the_tract()
		{
			var saleDate = new DateTime(2011, 11, 8);
			const string trustee = "Trustee 1";
			var filingCounty = TestObjects.AnyCounty;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var suit = Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save();

			var tract = suit
                .ReturnToCase()
                .NewTract()
				.Save();

			suit
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update();

			tract
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee)
				.SavePriorSale();

			var sales = IoCUtility.GetInstance<IMediator>().GetAllSales().ToList();
			sales.Count.ShouldBeEqualTo(1);

			var sale = sales.First();
			sale.SaleDate.ShouldBeEqualTo(saleDate);
			sale.County.ShouldBeEqualTo(filingCounty);
			sale.Tracts.Count.ShouldBeEqualTo(1);
			sale.Tracts.First().Status.ShouldBeEqualTo(TractSaleStatus.BidInTrust);
		}

		[Test][Retry(2)]
		public void Should_not_add_tract_to_sale_if_the_case_has_not_been_filed()
		{
			var saleDate = new DateTime(2011, 11, 8);
			const string trustee = "Trustee 1";

			var tractWrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee);

			try
			{
				tractWrapper.SavePriorSale();
				Assert.Fail("Should have thrown exception");
			}
			catch (Exception e)
			{
				e.Message.ShouldContain(GetCanAddTractToSale.TractCannotBeAddedWithoutFileDateToSaleErrorMessage);
			}
		}

		[Test][Retry(2)]
		public void Should_not_add_tract_to_sale_if_the_judgment_has_not_been_taken()
		{
			var saleDate = new DateTime(2011, 11, 8);
			const string trustee = "Trustee 1";
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var tractWrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee);

			try
			{
				tractWrapper.SavePriorSale();
				Assert.Fail("Should have thrown exception");
			}
			catch (Exception e)
			{
				e.Message.ShouldContain(GetCanAddTractToSale.TractCannotBeAddedWithoutJudgmentDateToSaleErrorMessage);
			}
		}

		[Test][Retry(2)]
		public void Should_not_add_tract_to_sale_if_there_are_current_sales_associated_with_the_tract()
		{
			WorkingSetListItemModel workingSetModel = null;
			SuitCaseTractModel3 tractModel = null;
			var saleDate = new DateTime(2011, 11, 8);
			const string trustee = "Trustee 1";
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var suit = Wrappers.Subcutaneous
				.NewSaleWorkingSet(saleDate, county)
				.GetModel(x => workingSetModel = x)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Save();

			var tractWrapper = suit
                .ReturnToCase()
                .NewTract()
				.Save();

			suit
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet();

			tractWrapper
				.GetModel(x => tractModel = x)
				.ReturnToCase()
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSetModel)
				.GoToAddTracts()
				.SelectTract(tractModel.Id)
				.AddTractsToSale();

			tractWrapper
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee);

			tractWrapper.SavePriorSale("There are active sales associated with this tract. Remove existing sales to add Prior sale", false);
			// Assert.Fail("Should have thrown exception");
		}
	}
}