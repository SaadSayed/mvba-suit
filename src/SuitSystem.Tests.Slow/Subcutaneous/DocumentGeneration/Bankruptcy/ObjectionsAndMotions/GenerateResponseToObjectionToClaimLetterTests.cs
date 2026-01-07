using System;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Bankruptcy.ObjectionsAndMotions
{
	[TestFixture]
	public class GenerateResponseToObjectionToClaimLetterTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate()
		{
			BankruptcyClaimantAngularModel claimant = null;
			var dateTime = new DateTime(2012, 3, 23);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);
			const string taxYears = "2010-2011";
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
				.GetModel(x => claimant = x)
                .SetAsFullClaimant()
                .Update()
                .ReturnToCase()
				.GotoGenerateDocuments()
				.SelectObjectionsAndMotions()
				.Select(DocumentType.ResponseToObjectionToClaim)
				.GotoGenerationDetails()
				.Set(x => x.SignDate = dateTime)
				.Set(x =>
				{
					var signingAttorney =TestObjects.AnyBankruptcySigningAttorney;
					x.SigningAttorney.SelectedValue = GetActiveAndSelectedAttorneysDropDownList.GetItem(signingAttorney);
				})
				.Set(x => x.TaxYears = taxYears)
				.SelectClaimant(claimant)
				.SelectClaimantTracts(claimant, DocumentType.ResponseToObjectionToClaim)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<BankruptcyTemplateData>("Subcutaneous/DocumentGeneration/TestData/response_to_objection_to_claim_letter.json");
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
                .SetAsFullClaimant()
                .Update()
                .ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClientLetters()
				.Select(DocumentType.DropTaxLetter)
				.GotoGenerationDetails()
				.Generate("No Claimants were selected.", false);
		}
	}
}