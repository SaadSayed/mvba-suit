using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Tests.Subcutaneous.Processes.DataEntry
{
	[TestFixture]
	public class NonMvbaClientTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_add_a_non_mvba_client_tax()
		{
			SuitCasePartyModel intervenorModel = null;
			const string taxYear = "2010";
			const decimal totalDue = 20.00m;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Save()
				.GetModel(x => intervenorModel = x)
				.ReturnToCase()
				.NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddParty = new DropDownListModel
					{
						SelectedValue = new KeyValue(intervenorModel.Id.ToInt32(), intervenorModel.Name)
					})
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue)
				.SaveNonMvbaClientTax();

			var nonMvbaClientTaxes = Wrappers.Subcutaneous.Repository.GetAll<NonMvbaClientTract>().ToList();
			nonMvbaClientTaxes.Count.ShouldBeEqualTo(1);
		}

		[Test][Retry(2)]
		public void Can_delete_an_existing_non_mvba_client()
		{
			SuitCasePartyModel intervenorModel = null;
			const string taxYear = "2010";
			const decimal totalDue = 20.00m;
			NonMvbaClientTractAngularModel nonMvbaClientTractModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Save()
				.GetModel(x => intervenorModel = x)
				.ReturnToCase()
				.NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddParty = new DropDownListModel
				{
					SelectedValue = new KeyValue(intervenorModel.Id.ToInt32(), intervenorModel.Name)
				})
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue)
				.SaveNonMvbaClientTax()
				.GetNonMvbaClientTaxModel(x => nonMvbaClientTractModel = x)
				.DeleteNonMvbaClientTax(nonMvbaClientTractModel.NonMvbaTractClients.FirstOrDefault(x => x.PartyId.ToString() == intervenorModel.Id)?.Id ?? 0);

			var nonMvbaClientTaxes = Wrappers.Subcutaneous.Repository.GetAll<NonMvbaClientTract>().ToList();
			nonMvbaClientTaxes.Count.ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Can_show_an_error_when_attempting_to_update_tax_year_of_a_deleted_nonMvbaClientTax_model()
		{
			SuitCasePartyModel intervenorModel = null;
			const string taxYear = "2010";
			const string newTaxYear = "2010";
			const decimal totalDue = 20.00m;
			NonMvbaClientTractAngularModel nonMvbaClientTractModel = null;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var wrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Save()
				.GetModel(x => intervenorModel = x)
				.ReturnToCase()
				.NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddParty = new DropDownListModel
				{
					SelectedValue = new KeyValue(intervenorModel.Id.ToInt32(), intervenorModel.Name)
				})
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue)
				.SaveNonMvbaClientTax()
				.GetNonMvbaClientTaxModel(x => nonMvbaClientTractModel = x)
				.DeleteNonMvbaClientTax(nonMvbaClientTractModel.NonMvbaTractClients.FirstOrDefault(x => x.PartyId.ToString() == intervenorModel.Id)?.Id ?? 0)
				.Set(x => x.NonMvbaClient.AddTaxYears = newTaxYear);

			wrapper.SaveNonMvbaClientTax("Add Party is required.", false);
		}

		[Test][Retry(2)]
		public void Can_update_an_existing_non_mvba_client_tax_year()
		{
			SuitCasePartyModel intervenorModel = null;
			const string taxYear = "2010";
			const string newTaxYear = "2010";
			const decimal totalDue = 20.00m;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Save()
				.GetModel(x => intervenorModel = x)
				.ReturnToCase()
				.NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddParty = new DropDownListModel
				{
					SelectedValue = new KeyValue(intervenorModel.Id.ToInt32(), intervenorModel.Name)
				})
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue)
				.SaveNonMvbaClientTax()
				.Set(x => x.NonMvbaClient.AddTaxYears = newTaxYear)
				.Update();

			var nonMvbaClientTaxes = Wrappers.Subcutaneous.Repository.GetAll<NonMvbaClientTract>().ToList();
			nonMvbaClientTaxes.Count.ShouldBeEqualTo(1);
			nonMvbaClientTaxes.First().TaxYear.ShouldBeEqualTo(newTaxYear);
		}

		[Test][Retry(2)]
		public void Can_update_an_existing_non_mvba_client_total_tax_due()
		{
			SuitCasePartyModel intervenorModel = null;
			const string taxYear = "2010";
			const decimal totalDue = 20.00m;
			const decimal newTotalDue = 30.00m;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewIntervenor()
				.Save()
				.GetModel(x => intervenorModel = x)
				.ReturnToCase()
				.NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddParty = new DropDownListModel
				{
					SelectedValue = new KeyValue(intervenorModel.Id.ToInt32(), intervenorModel.Name)
				})
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue)
				.SaveNonMvbaClientTax()
				.Set(x => x.NonMvbaClient.NonMvbaTractClients.First().TotalDue = newTotalDue)
				.Update();

			var nonMvbaClientTaxes = Wrappers.Subcutaneous.Repository.GetAll<NonMvbaClientTract>().ToList();
			nonMvbaClientTaxes.Count.ShouldBeEqualTo(1);
			nonMvbaClientTaxes.First().TotalDue.ShouldBeEqualTo(newTotalDue);
		}

		[Test][Retry(2)]
		public void Should_show_an_error_if_party_not_selected()
		{
			const string taxYear = "2010";
			const decimal totalDue = 20.00m;
			var county = TestObjects.AnyCounty;
			var court = TestObjects.AnyCourt;

			var wrapper = Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewTract()
				.Save()
				.Set(x => x.NonMvbaClient.AddTaxYears = taxYear)
				.Set(x => x.NonMvbaClient.AddTotalDue = totalDue);

			wrapper.SaveNonMvbaClientTax("Add Party is required.", false);
		}
	}
}