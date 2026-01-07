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
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Sale
{
	[TestFixture]
	public class GenerateNoticeOfSaleCoverLetterTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_is_a_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			DefendantAngularModel defendant = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(x => defendant = x)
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
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.GotoGenerationDetails()
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendant.Id,
					Selected = true
				}))
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_cover_letter.json");

			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(3);
			saleEvents.Single(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.NoticeOfSaleCoverLetter);

			var @case = repository.GetAll<Case>().Single();
			var caseEvents = @case.CaseHistory;
			caseEvents.Count.ShouldBeEqualTo(8);
			caseEvents.Single(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.NoticeOfSaleCoverLetter);
		}

		[Test][Retry(2)]
		public void Should_show_an_error_if_there_are_no_defendants_and_no_attorneys()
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

			var wrapper = caseWrapper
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
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.GotoGenerationDetails();

			try
			{
				wrapper.Generate();
				Assert.Fail("Should have thrown exception");
			}
			catch (Exception e)
			{
				e.Message.ShouldContain("No recipients selected. No document was generated.");
			}
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_included_if_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			DefendantAngularModel defendant = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(x => defendant = x)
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
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = true)
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendant.Id,
					Selected = true
				}))
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_cover_letter_include_withdrawn_tracts.json");
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_not_included_if_not_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			DefendantAngularModel defendant = null;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(m => activeWorkingSet = m)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.GetModel(x => defendant = x)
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
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = false)
				.Set(x => x.Defendants.Add(new LetterDefendantModel
				{
					Id = defendant.Id,
					Selected = true
				}))
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<SaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_sale_cover_letter_exclude_withdrawn_tracts.json");
		}
	}
}