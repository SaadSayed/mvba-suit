using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Sale
{
	[TestFixture]
	public class GenerateSheriffsDeedTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
        [Test][Retry(2)]
        [Ignore("Sale date")]
        public void Can_generate_if_the_re_sale_tract_is_sold()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

            suit
                .Edit()
                .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
				.EditTract(tract)
				.AddPriorSale()
				.SavePriorSale()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(tract.Id)
				.AddTractsToSale()
				.GotoEditTract(tract.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.Sold))
				.Set(x => x.PurchaserName = "Purchaser")
				.Update()
				.ReturnToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.SheriffsDeed)
				.GotoGenerationDetails()
				.Generate();

			var saleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/deed_resale.json");
			saleTemplateData.HasReSaleDeedTracts.ShouldBeTrue();
			saleTemplateData.ReSaleDeedTracts.Count.ShouldBeGreaterThan(0);

			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(1);
			saleEvents.First().Document.ShouldBeEqualTo(DocumentType.SheriffsDeed);

			var caseEvents = repository.GetAll<CaseEvent>().ToList();
			caseEvents.Count.ShouldBeEqualTo(1);
			caseEvents.First().Document.ShouldBeEqualTo(DocumentType.SheriffsDeed);
		}

		[Test][Retry(2)]
		public void Can_generate_if_the_tract_is_bid_in_trust()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtType.SelectedValue = GetCourtTypesDropDownList.GetItem(CourtType.District))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

            suit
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
				.AddTractsToSale()
				.GotoEditTract(tract.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
				.Set(x => x.Trustee = "Trustee")
				.Update()
				.ReturnToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.SheriffsDeed)
				.GotoGenerationDetails()
				.Generate();

			var saleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/deed_bidintrust.json");
			saleTemplateData.HasBidInTrustDeedTracts.ShouldBeTrue();
			saleTemplateData.BidInTrustDeedTracts.Count.ShouldBeGreaterThan(0);
		}

		[Test][Retry(2)]
		public void Can_generate_if_the_tract_is_sold()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 12, 31));
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var suit = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtType.SelectedValue = GetCourtTypesDropDownList.GetItem(CourtType.District))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

            suit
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
				.AddTractsToSale()
				.GotoEditTract(tract.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.Sold))
				.Set(x => x.PurchaserName = "Purchaser")
				.Update()
				.ReturnToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.SheriffsDeed)
				.GotoGenerationDetails()
				.Generate();

			var saleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/deed_sale.json");
			saleTemplateData.HasPurchaserDeedTracts.ShouldBeTrue();
			saleTemplateData.PurchaserDeedTracts.Count.ShouldBeGreaterThan(0);
		}
	}
}