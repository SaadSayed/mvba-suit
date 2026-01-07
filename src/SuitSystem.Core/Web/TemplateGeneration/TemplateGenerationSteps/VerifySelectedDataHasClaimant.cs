using System.Linq;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    public class VerifySelectedDataHasClaimant : IVerifySelectedDataHasClaimant
    {
        public const string NoTaxClaimRecordsForClaimantErrorMessage = "No tax claim records for claimant {0} {1}.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var claimant = selectedData.Claimant;
            if (claimant is null)
            {
                return GetDocumentGenerationStepResult(selectedData, "Claimant cannot be empty.");
            }

            var jurisdiction = claimant.Jurisdiction;
            var bankruptcyPropertyAccounts = selectedData.ClaimantTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => x.Jurisdiction == jurisdiction).ToList();

            var bankruptcyClaimTaxRecordsList = bankruptcyPropertyAccounts
                .Select(x => selectedData.DocumentType.TaxRecordSource.GetBankruptcyTaxRecords(selectedData, x))
                .Where(x => !(x is null || !x.Any()))
                .ToList();
// ReSharper disable once PossibleMultipleEnumeration
            var bankruptcyClaimTaxRecords = bankruptcyClaimTaxRecordsList.SelectMany(x => x).ToList();
            if (!bankruptcyClaimTaxRecords.Any())
            {
                var messageSpecifics = "after";
                if (selectedData.DocumentType == DocumentType.ProofOfClaim)
                {
                    messageSpecifics = "before";
                }

                return GetDocumentGenerationStepResult(selectedData, string.Format(NoTaxClaimRecordsForClaimantErrorMessage, messageSpecifics, selectedData.BankruptcyCase.DateFiled.DisplayAs_09_1976()));
            }

            return GetDocumentGenerationStepResult(selectedData, "");
        }

        private static DocumentGenerationStepResult GetDocumentGenerationStepResult(SelectedData selectedData, string message)
        {
            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                Claimant = selectedData.Claimant,
                DocumentType = selectedData.DocumentType,
                Result = string.IsNullOrEmpty(message) ? Notification.Empty : Notification.ErrorFor(message)
            };
        }
    }
}