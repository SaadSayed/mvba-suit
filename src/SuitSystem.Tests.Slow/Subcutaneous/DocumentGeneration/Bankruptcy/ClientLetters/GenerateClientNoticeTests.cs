using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Bankruptcy.ClientLetters
{
	[TestFixture]
	public class GenerateClientNoticeTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_NoticeOfBankruptcyFiling_if_there_are_tax_records_after_bankruptcy_file_date()
		{
			BankruptcyClaimantAngularModel claimant = null;
			var dateTime = new DateTime(2012, 3, 23);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);
            var jurisdiction = TestObjects.AnyJurisdiction;
            var otherJurisdiction = TestObjects.GetOrCreateJurisdiction();
            otherJurisdiction.SubjurisdictionsArePlaintiffs = true;

            const int taxYear = 2009;
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var otherSubjurisdiction = TestObjects.GetNewSubjurisdiction();
            otherSubjurisdiction.Jurisdiction = otherJurisdiction;

            Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save()
                .NewPropertyTaxRecord(otherSubjurisdiction.Id, taxYear, 50.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
                .Update()
                .NewPropertyTaxRecord(subjurisdiction.Id, taxYear + 1, 150.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear + 1))
                .Update()
				.ReturnToCase()
				.NewPotentialClaimant()
				.Save()
				.GetModel(x => claimant = x)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClientLetters()
				.Select(DocumentType.NoticeOfBankruptcyFiling)
				.GotoGenerationDetails()
				.Set(x => x.SignDate = dateTime)
				.SelectClaimant(claimant)
				.SelectClaimantTracts(claimant, DocumentType.NoticeOfBankruptcyFiling)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<BankruptcyTemplateData>("Subcutaneous/DocumentGeneration/TestData/notice_of_bankruptcy_filing.json");
		}

		[Test][Retry(2)]
		public void Cannot_generate_NoticeOfBankruptcyFiling_if_claimants_have_no_tax_records_after_bankruptcy_file_date()
		{
			BankruptcyClaimantAngularModel claimant = null;
            var taxYear = 2012;
            var dateTime = new DateTime(taxYear, 3, 23);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);
			var jurisdiction =TestObjects.AnyJurisdiction;

			var generator = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save()
				.ReturnToCase()
				.NewPotentialClaimant()
				.Save()
				.GetModel(x => claimant = x)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClientLetters()
				.Select(DocumentType.NoticeOfBankruptcyFiling)
				.GotoGenerationDetails()
				.Set(x => x.SignDate = dateTime)
				.SelectClaimant(claimant)
				.SelectClaimantTracts(claimant, DocumentType.NoticeOfBankruptcyFiling);

            generator
                .Generate(string.Format(VerifySelectedDataHasClaimant.NoTaxClaimRecordsForClaimantErrorMessage, "after", "02/" + taxYear), false);
		}

		[Test][Retry(2)]
		public void Cannot_generate_if_no_claimants_are_selected()
		{
			var jurisdiction =TestObjects.AnyJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save()
				.ReturnToCase()
				.NewPotentialClaimant()
				.Save()
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClientLetters()
				.Select(DocumentType.NoticeOfBankruptcyFiling)
				.GotoGenerationDetails()
				.Generate("No Claimants were selected.", false);
		}
	}
}