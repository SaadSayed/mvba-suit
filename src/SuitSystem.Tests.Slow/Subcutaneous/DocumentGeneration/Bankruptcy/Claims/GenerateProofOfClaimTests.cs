using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Processes;

namespace SuitSystem.Tests.Slow.Subcutaneous.DocumentGeneration.Bankruptcy.Claims
{
	[TestFixture]
	public class GenerateProofOfClaimTests : SubcutaneousIntegrationTestWithRepositoryAndFileSystemResetBeforeEachTest
	{
		[Test][Retry(2)]
		public void Can_generate_if_there_are_tax_records_before_bankruptcy_file_date()
		{
			BankruptcyClaimantAngularModel claimant = null;
			var dateTime = new DateTime(2012, 3, 26);
			Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SetCurrentDateTime(dateTime);

			var jurisdiction =TestObjects.AnyJurisdiction;
			var otherJurisdiction =TestObjects.GetOrCreateJurisdiction();
			otherJurisdiction.SubjurisdictionsArePlaintiffs = true;

			const int taxYear = 2010;
			var subjurisdiction =TestObjects.AnySubjurisdiction;
			var otherSubjurisdiction =TestObjects.GetNewSubjurisdiction();
			otherSubjurisdiction.Jurisdiction = otherJurisdiction;

			Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Set(x => x.DateFiled = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear + 1))
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x=> x.SitusAddress.Street = "123 Main St")
				.Set(x=> x.SitusAddress.City = "Round Rock")
				.Set(x=> x.SitusAddress.State.SelectedValue = GetStateDropDownListForCountryAngular.GetItem(State.Texas))
				.Set(x=> x.SitusAddress.ZipCode = "78665")
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save()
				.NewPropertyTaxRecord(otherSubjurisdiction.Id, taxYear, 50.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.NewPropertyTaxRecord(subjurisdiction.Id, taxYear + 1, 150.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear+1))
				.Update()
				.ReturnToCase()
				.NewPotentialClaimant(jurisdiction)
				.Save()
				.SetAsFullClaimant()
				.Update()
				.GetModel(x => claimant = x)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClaims()
				.Select(DocumentType.ProofOfClaim)
				.GotoGenerationDetails()
				.Set(x => x.SignDate = dateTime)
				.SelectClaimant(claimant)
				.SelectClaimantTracts(claimant, DocumentType.ProofOfClaim)
				.Generate();

			ITestFileSystemExtensions.VerifyDataMessageContent<BankruptcyTemplateData>("Subcutaneous/DocumentGeneration/TestData/proof_of_claim.json");

			var caseEvent = Repository.GetAll<BankruptcyCaseEvent>().FirstOrDefault(x => x.Document == DocumentType.ProofOfClaim);
			caseEvent.ShouldNotBeNull();
		}

		[Test][Retry(2)]
		public void Cannot_generate_if_claimants_have_no_claim_tax_records_before_bankruptcy_file_date()
		{
			BankruptcyClaimantAngularModel claimant = null;
			const int taxYear = 2010;
			var jurisdiction =TestObjects.AnyJurisdiction;

			var generator = Web.Tests.Subcutaneous.Wrappers.Subcutaneous
				.NewBankruptcy()
				.Set(x => x.DateFiled = new DateTime(taxYear, 2, 1))
				.Save()
				.NewTract()
				.Save()
				.NewPropertyAccount()
				.Set(x => x.AccountNumber = "abc123")
				.Set(x => x.Jurisdiction.SelectedValue = GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(jurisdiction, false))
                .Set(x => x.PropertyType.SelectedValue = new DropDownListItemModel(PropertyAccountType.Real.Key, null))
				.Save()
				.NewPropertyTaxRecord(TestObjects.AnySubjurisdiction.Id, taxYear, 50.0m, SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(taxYear))
				.Update()
				.ReturnToCase()
				.NewPotentialClaimant()
				.Save()
				.SetAsFullClaimant()
				.Update()
				.GetModel(x => claimant = x)
				.ReturnToCase()
				.GotoGenerateDocuments()
				.SelectClaims()
				.Select(DocumentType.ProofOfClaim)
				.GotoGenerationDetails()
				.SelectClaimant(claimant);

			try
			{
				generator
					.Generate();
			}
			catch (Exception exception)
			{
				var specificMessage = string.Format(VerifySelectedDataHasClaimant.NoTaxClaimRecordsForClaimantErrorMessage, "before", "02/"+taxYear);
				exception.Message.ShouldBeEqualTo("expected message type Success but was Failure with message: Failure: " + specificMessage);
			}
		}

		[Test][Retry(2)]
		public void Cannot_generate_if_no_claimants_are_selected()
		{
			Exception expectedException = null;
			try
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
					.SelectClaims()
					.Select(DocumentType.ProofOfClaim)
					.GotoGenerationDetails()
					.Generate();
			}
			catch (Exception exception)
			{
				expectedException = exception;
			}

            Assert.That(expectedException?.Message, Is.EqualTo("expected message type Success but was Failure with message: Failure: No Claimants were selected."));
		}
	}
}