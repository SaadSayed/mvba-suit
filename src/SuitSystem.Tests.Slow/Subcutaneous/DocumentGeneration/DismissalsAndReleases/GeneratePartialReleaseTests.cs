using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.DismissalsAndReleases
{
	[TestFixture]
	public class GeneratePartialReleaseTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_not_dismiss_a_tract_if_it_is_sale_pending_in_a_Sale()
		{
			WorkingSetListItemModel workingSet = null;
			SuitCaseTractModel3 tractModel = null;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(x => workingSet = x)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tractModel = x)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase();

			caseWrapper
                .Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(workingSet.Id)
				.AddToWorkingSet();

			caseWrapper
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet)
				.GoToAddTracts()
				.SelectTract(tractModel.Id)
				.AddTractsToSale();

			var detailWrapper = caseWrapper
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id);
			try
			{
				detailWrapper.Generate();
				Assert.Fail("Should have thrown exception");
			}
			catch (Exception e)
			{
				var partialMessage = GetCanDismissTract.TractCannotBeDismissedReleasedAsItIsPendingSaleErrorMessage.Substring(0, GetCanDismissTract.TractCannotBeDismissedReleasedAsItIsPendingSaleErrorMessage.LastIndexOf("{", StringComparison.CurrentCulture));
				e.Message.ShouldStartWith("expected message type Success but was Failure with message: Failure: " + partialMessage, e.Message);
			}
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			DefendantAngularModel defendantModel = null;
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
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.Nonsuit)
				.GotoGenerationDetails()
				.Generate()
				.ReturnToCase()
				.GotoGenerateDocuments(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message, false);
		}

		[Test][Retry(2)]
		public void Can_release_if_there_are_no_defendants_and_no_tracts()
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
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.Generate();
		}

		[Test][Retry(2)]
		public void Can_release_a_Defendant_and_generate()
		{
			DefendantAngularModel defendantModel = null;
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSuit()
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
				.GetModel(m => defendantModel = m)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.Set(x => x.SignYear = 2011.ToString())
				.DismissDefendantById(defendantModel.Id)
				.Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			var @case = cases.First();
			@case.Defendants.Count.ShouldBeEqualTo(1);
			var defendant = @case.Defendants.First();
			defendant.Inactive.ShouldBeTrue();

			VerifyDefendantReleaseMessage();
		}

		[Test][Retry(2)]
		public void Should_dismiss_tract__and_generate_document_if_it_is_bid_in_trust_in_a_Sale()
		{
			WorkingSetListItemModel workingSet = null;
			SuitCaseTractModel3 tractModel = null;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewSaleWorkingSet()
				.GetModel(x => workingSet = x)
				.NewSuit()
				.Set(x => x.County.SelectedValue = GetCountiesDropDownList.GetItem(county))
				.Set(x => x.CourtNumber.SelectedValue = CourtNumbersDropDownList.GetItem(court))
				.Set(x => x.FileDate = new DateTime(2011, 11, 8))
				.Set(x => x.CauseNumber = "C1234")
				.Save()
                .ReturnToCase()
                .NewPlaintiff()
				.Save()
				.ReturnToCase()
				.NewTract()
				.Save()
				.GetModel(x => tractModel = x)
				.NewPropertyAccount()
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase();

			caseWrapper
                .Edit()
				.Set(x => x.JudgmentDate = new DateTime(2011, 11, 8))
				.Update()
                .ReturnToCase()
                .SetWorkingSetToAddCaseTo(workingSet.Id)
				.AddToWorkingSet();

			caseWrapper
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet)
				.GoToAddTracts()
				.SelectTract(tractModel.Id)
				.AddTractsToSale()
				.GotoEditTract(tractModel.Id)
				.Set(x => x.Status.SelectedValue = GetTractSaleStatusesDropDownList.GetItem(TractSaleStatus.BidInTrust))
				.Update()
				.ReturnToSale();

			caseWrapper
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.PartialReleaseOfJudgment)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id)
				.Generate();

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Tract>().Any(x => x.Inactive).ShouldBeTrue();
		}

		private static void VerifyDefendantReleaseMessage()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<DismissalAndReleaseTemplateData>("Subcutaneous/DocumentGeneration/TestData/partial_release_defendant.json");
		}
    }
}