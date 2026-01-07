using System;
using System.Linq;

using FluentAssert;

using MvbaCore.Services;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Sale
{
	[TestFixture]
	public class GenerateOrderOfSaleFromCaseTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2011, 8, 15));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			        .NewSuit()
			        .Save()
			        .ReturnToCase()
			        .NewPlaintiff()
			        .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
					.Save()
			        .ReturnToCase()
			        .NewTract()
			        .Save()
			        .NewPropertyAccount()
			        .Save()
					.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
			        .Update()
			        .ReturnToCase()
			        .NewDefendant()
			        .Save()
			        .ReturnToCase()
			        .GotoGenerateDocuments()
			        .SelectSale()
			        .Select(DocumentType.OrderOfSale)
			        .GotoGenerationDetails()
					.Set(x => x.IssueYear = 2011)
			        .Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			VerifyMessage();

			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(0);

			var caseEvents = repository.GetAll<CaseEvent>().ToList();
			caseEvents.Count.ShouldBeEqualTo(4);
			caseEvents.Single(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.OrderOfSale);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
				.Set(x => x.ControlNumber = "MONDAY")
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.Nonsuit)
				.GotoGenerationDetails()
				.Generate()
				.ReturnToCase()
				.GotoGenerateDocumentsButIgnoreInformationalMessage(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_defendants_but_no_tracts()
		{
			Exception expectedException = null;
			try
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.NewDefendant()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocumentsButIgnoreInformationalMessage()
					.SelectSale()
					.Select(DocumentType.OrderOfSale)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: No tracts selected."));
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_there_are_no_defendants_and_no_tracts()
		{
			Exception expectedException = null;
			try
			{
				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewSuit()
					.Set(x => x.ControlNumber = "MONDAY")
					.Save()
					.ReturnToCase()
					.NewPlaintiff()
					.Save()
					.ReturnToCase()
					.GotoGenerateDocuments()
					.SelectSale()
					.Select(DocumentType.OrderOfSale)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

			Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: No tracts selected."));
		}

		private static void VerifyMessage()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_from_case.json");
		}
	}

	[TestFixture]
	public class GenerateOrderOfSaleFromSaleTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void BidInTrust_tracts_are_not_included()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			const int taxYear1 = 2010;
			const int taxYear2 = 2011;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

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
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract1 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear1))
			                          .Update()
			                          .ReturnToCase()
			                          .NewTract()
			                          .Save()
			                          .GetModel(x => tract2 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear2))
			                          .Update()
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
				.GotoEditTract(tract1.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
				.Set(x => x.Trustee = "Trustee")
				.Update()
				.ReturnToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Generate();

			var data = ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_exclude_bidintrust_tracts.json");
			data.TaxRecordSummaryTemplateData.TotalDue.ShouldBeEqualTo(361.58m, () => "data.TaxRecordSummaryTemplateData.TotalDue should be 361.58m but is " + data.TaxRecordSummaryTemplateData.TotalDue);
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_is_a_sale()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract = null;
			const int taxYear = 2010;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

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
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
			                          .Update()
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
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_from_sale.json");
		}

		[Test][Retry(2)]
		public void Each_case_gets_its_own_document_containing_only_its_own_tracts()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 firstCaseTract = null;
			SuitCaseTractModel3 secondCaseTract = null;
			const int taxYear = 2010;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2013, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			const decimal firstCaseBaseTax = 121.5m;
			var saleWorkingSet = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			                             .NewSaleWorkingSet()
			                             .GetModel(m => activeWorkingSet = m);

            SuitCaseEditModel firstCaseModel = null;
            saleWorkingSet
                .NewSuit()
                .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
                .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
                .Set(x => x.FileDate = new DateTime(2011, 11, 8))
                .Set(x => x.CauseNumber = "C1234")
                .Save()
                .ReturnToCase()
                .NewDefendant()
                .Save()
                .ReturnToCase()
                .NewPlaintiff()
                .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
                .Save()
                .ReturnToCase()
                .NewTract()
                .Save()
                .GetModel(x => firstCaseTract = x)
                .NewPropertyAccount()
                .Save()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear, firstCaseBaseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .ReturnToCase()
                .Edit()
                .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
                .Update()
                .GetModel(x => firstCaseModel = x)
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
                .AddToWorkingSet();

			const decimal secondCaseBaseTax = 243.0m;
			saleWorkingSet
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2013, 2, 7))
				.Set(x => x.CauseNumber = "C5678")
				.Save()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.NewPlaintiff()
				.Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => secondCaseTract = x)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear, secondCaseBaseTax, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.Edit()
				.Set(x => x.JudgmentDate = new DateTime(2013, 2, 7))
				.Update()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(activeWorkingSet.Id)
				.AddToWorkingSet();

			saleWorkingSet
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(activeWorkingSet)
				.GoToAddTracts()
				.SelectTract(firstCaseTract.Id)
				.SelectTract(secondCaseTract.Id)
				.AddTractsToSale()
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Generate();

			var dataFiles = ITestFileSystemExtensions.GetMessages(1);
			var fileSystemService = IoCUtility.GetInstance<IFileSystemService>();
			var fileContent = dataFiles.Select(x => fileSystemService.ReadAllText(x.Data)).ToList();
			var firstCaseData = fileContent.First(x => x.Contains(firstCaseModel.CauseNumber));
			var secondCaseData = fileContent.First(x => x != firstCaseData);

			firstCaseData.Contains(firstCaseTract.AccountNumber).ShouldBeTrue();
			firstCaseData.Contains(secondCaseTract.AccountNumber).ShouldBeFalse();

			secondCaseData.Contains(secondCaseTract.AccountNumber).ShouldBeTrue();
			secondCaseData.Contains(firstCaseTract.AccountNumber).ShouldBeFalse();

			var repository = IoCUtility.GetInstance<IRepository>();
			var saleEvents = repository.GetAll<SaleEvent>().ToList();
			saleEvents.Count.ShouldBeEqualTo(5);
			saleEvents.Last(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.OrderOfSale);

			var caseEvents = repository.GetAll<CaseEvent>().ToList();
			caseEvents.Count.ShouldBeEqualTo(16);
			caseEvents.Last(x=>x.Event.EventCategory == EventCategoryType.Documents).Document.ShouldBeEqualTo(DocumentType.OrderOfSale);
		}

		[Test][Retry(2)]
		public void Tracts_that_are_BidInTrust_in_a_sale_are_included()
		{
			WorkingSetListItemModel workingSetModel = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			const int taxYear1 = 2010;
			const int taxYear2 = 2011;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			                          .NewSaleWorkingSet()
			                          .GetModel(m => workingSetModel = m)
			                          .NewSuit()
									  .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
									  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
									  .Set(x => x.FileDate = new DateTime(2011, 11, 8))
			                          .Set(x => x.CauseNumber = "C1234")
			                          .Save()
			                          .ReturnToCase()
			                          .NewDefendant()
			                          .Save()
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract1 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear1))
			                          .Update()
			                          .ReturnToCase()
			                          .NewTract()
			                          .Save()
			                          .GetModel(x => tract2 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear2))
			                          .Update()
			                          .ReturnToCase();

			caseWrapper
                .Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(workingSetModel.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSetModel)
				.GoToAddTracts()
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GotoEditTract(tract1.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
				.Set(x => x.Trustee = "Trustee")
				.Update()
				.ReturnToSale();

			caseWrapper
				.SwitchWorkingSet(workingSetModel)
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSetModel)
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Set(x => x.SignYear = 2011)
				.Set(x => x.IssueYear = 2011)
				.Generate();

			var orderOfSaleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_exclude_bidintrust_tracts_in_an_existing_sale.json");
			orderOfSaleTemplateData.TaxRecordSummaryTemplateData.Tracts.Count(x => x.AccountNumber == tract1.AccountNumber).ShouldBeEqualTo(1);
		}

		[Test][Retry(2)]
		public void Tracts_that_are_BidInTrust_in_another_sale_and_sale_pending_on_current_sale_are_not_included()
		{
			WorkingSetListItemModel workingSet1 = null;
			WorkingSetListItemModel workingSet2 = null;
			CreateSaleWorkingSetAngular.Request addWorkingSetModel = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			const int taxYear1 = 2010;
			const int taxYear2 = 2011;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			                          .NewSaleWorkingSet()
			                          .GetModel(m => workingSet2 = m)
									  .GetAddWorkingSetModel(x => addWorkingSetModel = x)
									  // ReSharper disable once PossibleInvalidOperationException
									  .NewSaleWorkingSet(addWorkingSetModel.SaleDate.GetDate().AddDays(-1),TestObjects.AnyCounty)
			                          .GetModel(m => workingSet1 = m)
			                          .NewSuit()
									  .Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
									  .Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
									  .Set(x => x.FileDate = new DateTime(2011, 11, 8))
			                          .Set(x => x.CauseNumber = "C1234")
			                          .Save()
			                          .ReturnToCase()
			                          .NewDefendant()
			                          .Save()
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract1 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear1))
			                          .Update()
			                          .ReturnToCase()
			                          .NewTract()
			                          .Save()
			                          .GetModel(x => tract2 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear2))
			                          .Update()
			                          .ReturnToCase();

            caseWrapper
                .Edit()
                .Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
				.ReturnToCase()
				.SetWorkingSetToAddCaseTo(workingSet1.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet1)
				.GoToAddTracts()
				.SelectTract(tract1.Id)
				.SelectTract(tract2.Id)
				.AddTractsToSale()
				.GotoEditTract(tract1.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
				.Set(x => x.Trustee = "Trustee")
				.Update()
				.ReturnToSale();

			caseWrapper
				.SwitchWorkingSet(workingSet2)
				.SetWorkingSetToAddCaseTo(workingSet2.Id)
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet2)
				.GoToAddTracts()
				.SelectTract(tract1.Id)
				.AddTractsToSale();

			caseWrapper
				.SwitchWorkingSet(workingSet1)
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet1)
				.GotoGenerateDocuments()
				.SelectSale()
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Set(x => x.SignYear = 2011)
				.Set(x => x.IssueYear = 2011)
				.Generate();

			var orderOfSaleTemplateData = ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_exclude_bidintrust_tracts_in_another_sale.json");

			orderOfSaleTemplateData.TaxRecordSummaryTemplateData.Tracts.Count(x => x.AccountNumber == tract1.AccountNumber).ShouldBeEqualTo(0);
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_included_if_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			const int taxYear1 = 2010;
			const int taxYear2 = 2011;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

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
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract1 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear1))
			                          .Update()
			                          .ReturnToCase()
			                          .NewTract()
			                          .Save()
			                          .GetModel(x => tract2 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear2))
			                          .Update()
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
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = true)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_include_withdrawn_tracts.json");
		}

		[Test][Retry(2)]
		public void Withdrawn_tracts_are_not_included_if_not_requested()
		{
			WorkingSetListItemModel activeWorkingSet = null;
			SuitCaseTractModel3 tract1 = null;
			SuitCaseTractModel3 tract2 = null;
			const int taxYear1 = 2010;
			const int taxYear2 = 2011;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 7, 1));
			var subjurisdiction =TestObjects.AnySubjurisdiction;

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
			                          .ReturnToCase()
			                          .NewPlaintiff()
			                          .Set(x => x.Name = subjurisdiction.Jurisdiction.PlaintiffLongName)
			                          .Save()
			                          .ReturnToCase()
									  .NewTract()
			                          .Save()
			                          .GetModel(x => tract1 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear1, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear1))
			                          .Update()
			                          .ReturnToCase()
			                          .NewTract()
			                          .Save()
			                          .GetModel(x => tract2 = x)
			                          .NewPropertyAccount()
			                          .Save()
									  .NewPropertyTaxRecord(subjurisdiction.Id, taxYear2, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear2))
			                          .Update()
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
				.Select(DocumentType.OrderOfSale)
				.GotoGenerationDetails()
				.Set(x => x.IncludeWithdrawnTracts = false)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<OrderOfSaleTemplateData>("Subcutaneous/DocumentGeneration/TestData/order_of_sale_exclude_withdrawn_tracts.json");
		}
	}
}