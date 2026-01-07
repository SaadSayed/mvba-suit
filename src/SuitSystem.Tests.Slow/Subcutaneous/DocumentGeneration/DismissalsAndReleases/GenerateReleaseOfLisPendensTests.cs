using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Controllers.Actions.Suit;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.DismissalsAndReleases
{
	[TestFixture]
	public class GenerateReleaseOfLisPendensTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_from_Case_details_page()
		{
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(new DateTime(2012, 11, 30));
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
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewDefendant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.ReleaseOfLisPendens)
				.GotoGenerationDetails()
				.Set(x => x.SignYear = 2011.ToString())
				.Generate();

			var cases = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<Case>().ToList();
			cases.Count.ShouldBeEqualTo(1);

			VerifyMessage();
		}

		[Test][Retry(2)]
		public void Can_generate_if_the_case_has_been_dismissed()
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
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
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
				.GotoGenerateLisPendensAfterDismissal()
				.SelectDismissalsAndReleases()
				.Select(DocumentType.ReleaseOfLisPendens)
				.GotoGenerationDetails()
				.Generate();
		}

		[Test][Retry(2)]
		public void Can_generate_if_there_are_defendants_but_no_tracts()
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
				.SelectDismissalsAndReleases()
				.Select(DocumentType.ReleaseOfLisPendens)
				.GotoGenerationDetails()
				.Generate();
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
				.Select(DocumentType.ReleaseOfLisPendens)
				.GotoGenerationDetails()
				.Generate();
		}

		[Test][Retry(2)]
		public void Should_generate_document_and_be_able_to_dismiss_the_tract_if_it_is_in_a_Sale()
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
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 121.5m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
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
				.Select(DocumentType.ReleaseOfLisPendens)
				.GotoGenerationDetails()
				.DismissTractById(tractModel.Id);

			detailWrapper.Generate();
		}

		private static void VerifyMessage()
		{
			ITestFileSystemExtensions.VerifyDataMessageContent<DismissalAndReleaseTemplateData>("Subcutaneous/DocumentGeneration/TestData/release_of_lis_pendens.json");
		}
	}
}