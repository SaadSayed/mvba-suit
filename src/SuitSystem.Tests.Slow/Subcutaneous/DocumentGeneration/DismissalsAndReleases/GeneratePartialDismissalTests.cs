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
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.DismissalsAndReleases
{
	[TestFixture]
	public class GeneratePartialDismissalTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_dismiss_a_Defendant_and_generate()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2014, 7, 21));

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
				.Select(DocumentType.PartialDismissal)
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

			VerifyDefendantDismissalMessage();
		}

        [Test][Retry(2)]
        [Ignore("manual")]
        public void Can_dismiss_a_Tract_and_generate()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 1));

			SuitCaseTractModel3 tractModel = null;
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
				.GetModel(m => tractModel = m)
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
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.Set(x => x.SignYear = 2011.ToString())
				.DismissTractById(tractModel.Id)
				.Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);
			var @case = cases.First();

			VerifyMarkedTractsInactive(@case);
			VerifyTractDismissalMessage();
		}

		[Test][Retry(2)]
		public void Can_not_dismiss_a_tract_if_the_tract_is_in_a_Sale()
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
				.AddToWorkingSet()
				.GotoMyWorkingSets()
				.EditWorkingSet_ExpectSale(workingSet)
				.GoToAddTracts()
				.SelectTract(tractModel.Id)
				.AddTractsToSale();

			var detailWrapper = caseWrapper
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
                .Select(DocumentType.PartialDismissal)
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
            // ReSharper disable once NotAccessedVariable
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
		public void Can_generate_if_there_are_no_defendants_and_no_tracts()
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
                .Select(DocumentType.PartialDismissal)
				.GotoGenerationDetails()
				.Generate();
		}

		private static void VerifyDefendantDismissalMessage()
		{
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/motion_for_partial_dismiss_defendant.json", DocumentType.MotionForPartialDismissal);
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/order_of_partial_dismiss_defendant.json", DocumentType.OrderOfPartialDismissal);
		}

		private static void VerifyMarkedTractsInactive(Case @case)
		{
			@case.Tracts.Count.ShouldBeEqualTo(1);
			var tract = @case.Tracts.First();
			tract.Inactive.ShouldBeTrue();
		}

		private static void VerifyTractDismissalMessage()
		{
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/motion_for_partial_dismiss_tract.json", DocumentType.MotionForPartialDismissal);
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/order_of_partial_dismiss_tract.json", DocumentType.OrderOfPartialDismissal);
		}
	}
}