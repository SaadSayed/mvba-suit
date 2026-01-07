using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateSteps;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.DismissalsAndReleases
{
	[TestFixture]
	public class GenerateDismissalAndDissolutionOfTaxWarrantTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 30));
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			        .NewTaxWarrant()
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
			        .Select(DocumentType.DismissalAndDissolution)
			        .GotoGenerationDetails()
			        .Set(x => x.SignYear = 2011.ToString())
			        .Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			var @case = cases.First();
			@case.Inactive.ShouldBeTrue();
			@case.Defendants.Count.ShouldBeEqualTo(1);

			VerifyCaseDismissalMessage();
		}

		[Test][Retry(2)]
		public void Can_not_dismiss_if_the_case_has_tracts_in_a_Sale()
		{
			WorkingSetListItemModel workingSet = null;
			SuitCaseTractModel3 tractModel = null;
			const int taxYear = 2009;
			var county =TestObjects.AnyCounty;
			var court =TestObjects.AnyCourt;

			var caseWrapper = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
			                          .NewSaleWorkingSet()
			                          .GetModel(x => workingSet = x)
			                          .NewTaxWarrant()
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
			                          .ReturnToCase()
                                      .Edit();

			caseWrapper
				.Set(x => x.JudgmentType.SelectedValue = GetJudgmentTypesDropDownList.GetItem(JudgmentType.Judgment))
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
                .ReturnToCase()
                .GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.DismissalAndDissolution)
				.GotoGenerationDetails();
			try
			{
				detailWrapper.Generate();
				Assert.Fail("Should have thrown exception");
			}
			catch (Exception e)
			{
				var partialMessage = GetCanDismissCase.CaseCannotBeDismissedReleasedAsOneOrMoreOfItsTractsAreInTheFollowingSalesErrorMessage.Substring(0, GetCanDismissCase.CaseCannotBeDismissedReleasedAsOneOrMoreOfItsTractsAreInTheFollowingSalesErrorMessage.LastIndexOf("{", StringComparison.CurrentCulture));
				e.Message.ShouldStartWith("expected message type Success but was Failure with message: Failure: " + partialMessage, e.Message);
			}
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_has_been_dismissed()
		{
			const int taxYear = 2009;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewTaxWarrant()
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
				.GotoGenerateDocuments(VerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens.Message, false);
		}

		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_is_a_Suit()
		{
			Exception expectedException = null;
			try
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
					.Select(DocumentType.DismissalAndDissolution)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseIsATaxWarrant.Message));
		}
		[Test][Retry(2)]
		public void Can_not_generate_if_the_case_is_an_Intervention()
		{
			Exception expectedException = null;
			try
			{
				const int taxYear = 2009;

				Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewIntervention()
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
					.Select(DocumentType.DismissalAndDissolution)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: " + VerifyThatCaseIsATaxWarrant.Message));
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_are_no_defendants_and_no_tracts()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
					.NewTaxWarrant()
				.Set(x => x.ControlNumber = "MONDAY")
			        .Save()
                    .ReturnToCase()
                    .NewPlaintiff()
			        .Save()
			        .ReturnToCase()
			        .GotoGenerateDocuments()
			        .SelectDismissalsAndReleases()
					.Select(DocumentType.DismissalAndDissolution)
			        .GotoGenerationDetails()
			        .Generate();
		}

		private static void VerifyCaseDismissalMessage()
		{
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/dismissal_and_dissolution_motion.json", DocumentType.MotionForDismissalAndDissolution);
            ITestFileSystemExtensions.VerifyDataMessageContentWhereMultipleMessagesExist("Subcutaneous/DocumentGeneration/TestData/dismissal_and_dissolution_order.json", DocumentType.OrderOfDismissalAndDissolutionTaxWarrantPersonalProperty);
		}
	}
}