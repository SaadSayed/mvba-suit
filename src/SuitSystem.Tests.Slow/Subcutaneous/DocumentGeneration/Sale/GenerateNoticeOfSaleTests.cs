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
	public class GenerateNoticeOfSaleTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_is_a_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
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
				.AddTractsToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.NoticeOfSale)
				.GotoGenerationDetails()
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale.json");
			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(3);
			saleEvents.Single(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.NoticeOfSale);

			var @case = repository.GetAll<Case>().Single();
			var caseEvents = @case.CaseHistory;
			caseEvents.Count.ShouldBeEqualTo(8);
			caseEvents.Single(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.NoticeOfSale);
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_included_if_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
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
				.GetModel(x => tract1 = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract2 = x)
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
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GoToRemoveTracts()
				.SelectTract(tract1.Id)
				.RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn)
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.NoticeOfSale)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = true)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_include_withdrawn_tracts.json");
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_not_included_if_not_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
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
				.GetModel(x => tract1 = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract2 = x)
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
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GoToRemoveTracts()
				.SelectTract(tract1.Id)
				.RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn)
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.NoticeOfSale)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = false)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_exclude_withdrawn_tracts.json");
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_that_are_part_of_resale_are_included_if_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			var saleDate = new DateTime(2011, 10, 8);
			const string trustee = "Trustee 1";
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtType.SelectedValue = GetCourtTypesDropDownList.GetItem(CourtType.District))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save();

			var tractWrapper = caseWrapper
                .ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract1 = x);

			tractWrapper
				.NewPropertyAccount()
				.Save();

			caseWrapper
                .ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tract2 = x)
				.NewPropertyAccount()
				.Save()
				.ReturnToCase();

			caseWrapper
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update();

			tractWrapper
				.AddPriorSale()
				.Set(x => x.PriorSale.AddSaleDate = saleDate)
				.Set(x => x.PriorSale.AddTrustee = trustee)
				.SavePriorSale();

            caseWrapper
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GoToRemoveTracts()
				.SelectTract(tract1.Id)
				.RemoveTractsFromSale(ReasonToRemoveTractFromSale.Withdrawn)
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.NoticeOfSale)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = true)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_include_withdrawn_tracts_that_are_part_of_resale.json");
		}
	}
}