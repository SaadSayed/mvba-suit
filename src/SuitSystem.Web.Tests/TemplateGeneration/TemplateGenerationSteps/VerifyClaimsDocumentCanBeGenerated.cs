using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Web.Tests.TemplateGeneration.TemplateGenerationSteps
{
	[UsedImplicitly]
	public class VerifyClaimsDocumentCanBeGenerated
	{
		[TestFixture]
		public class When_asked_to_verify_if_a_document_can_be_generated
		{
			private BankruptcyClaimTaxRecord _bankruptcyClaimTaxRecord;
			private BankruptcyPropertyAccount _bankruptcyPropertyAccount;
			private BankruptcyTract _bankruptcyTract;
			private Jurisdiction _jurisdiction;
			private DocumentGenerationStepResult _notification;
			private SelectedData _selectedData;
			private TemplateData _templateData;
			private IVerifySelectedDataHasClaimant _verifySelectedDataHasClaimant;

			[SetUp]
			public void BeforeEachTest()
			{
				_verifySelectedDataHasClaimant = new VerifySelectedDataHasClaimant();
				_selectedData = new SelectedData
					{
						DocumentType = DocumentType.ProofOfClaim,
						BankruptcyCase = new BankruptcyCase
							{
								Id = 1
							}
					};

				_bankruptcyClaimTaxRecord = new BankruptcyClaimTaxRecord
					{
						Id = 4,
						BaseTax = 1000,
						TotalDue = 1200,
						TaxYear = 2004,
						Subjurisdiction = new Subjurisdiction
							{
								Id = 2,
								ContractLongName = "Subjurisdiction"
							},
						DueDate = SuitSystem.Core.Extensions.DateTimeExtensions.GetDelinquencyDate(2011),
						ClaimType = BankruptcyClaimType.ProofOfClaim
					};
				_jurisdiction = new Jurisdiction
					{
						Id = 3,
						ContractLongName = "Jurisdiction",
						ContractSortName = "Jurisdiction"
					};
				_bankruptcyPropertyAccount = new BankruptcyPropertyAccount
					{
						Id = 3,
						AccountNumber = "A1234",
						Jurisdiction = _jurisdiction
					};
				_templateData = new TemplateData();
			}

			[Test][Retry(2)]
			public void Given_a_claimant_with_claim_tax_records()
			{
				Test.Given(_verifySelectedDataHasClaimant)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(Claimant_with_claim_tax_records)
					.Should(Return_empty_notification)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_claimant()
			{
				Test.Given(_verifySelectedDataHasClaimant)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(null_claimant)
					.Should(Return_error_notification)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Given_a_claimant_with_no_claim_tax_records()
			{
				Test.Given(_verifySelectedDataHasClaimant)
					.When(Asked_to_verify_if_a_document_can_be_generated)
					.With(claimant_with_no_claim_tax_records)
					.Should(Return_error_notification)
					.Verify();
			}

			private void Asked_to_verify_if_a_document_can_be_generated()
			{
				_notification = _verifySelectedDataHasClaimant.Execute(_templateData, _selectedData);
			}

			private void Claimant_with_claim_tax_records()
			{
				_selectedData.Claimant = new Claimant
					{
						Jurisdiction = _jurisdiction
					};

				_bankruptcyPropertyAccount.BankruptcyClaimTaxRecords.Add(_bankruptcyClaimTaxRecord);
				_bankruptcyTract = new BankruptcyTract
					{
						Id = 1,
						AccountNumber = "A1234"
					};
				_bankruptcyTract.BankruptcyPropertyAccounts.Add(_bankruptcyPropertyAccount);
				_selectedData.BankruptcyCase.BankruptcyTracts.Add(_bankruptcyTract);
				var temp = _selectedData.ClaimantTracts.ToList(); // because _selectedData.ClaimantTracts is IReadOnlyList
				temp.Add(_bankruptcyTract);
				_selectedData.ClaimantTracts = temp;
			}

			private void claimant_with_no_claim_tax_records()
			{
				_selectedData.Claimant = new Claimant
					{
						Jurisdiction = _jurisdiction
					};
				
				_bankruptcyTract = new BankruptcyTract
					{
						Id = 1,
						AccountNumber = "A1234"
					};
				_bankruptcyTract.BankruptcyPropertyAccounts.Add(_bankruptcyPropertyAccount);
				_selectedData.BankruptcyCase.BankruptcyTracts.Add(_bankruptcyTract);
			}

			private void Return_empty_notification()
			{
				_notification.Result.IsValid.ShouldBeTrue();
			}

			private void Return_error_notification()
			{
				_notification.Result.IsValid.ShouldBeFalse();
			}

			private void null_claimant()
			{
				_selectedData.Claimant = null;
			}
		}
	}
}