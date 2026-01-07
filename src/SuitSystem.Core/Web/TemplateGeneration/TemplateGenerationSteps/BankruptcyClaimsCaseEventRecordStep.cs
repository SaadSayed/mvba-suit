using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class BankruptcyClaimsCaseEventRecordStep : IBankruptcyClaimsCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyClaimsCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var bankruptcyCaseEvent = GetBankruptcyCaseEventForClaims(templateData, selectedData);
            var result = _mediator.SaveToSqlServer(bankruptcyCaseEvent);

            var jurisdiction = selectedData.Claimant.Jurisdiction;

            var bankruptcyPropertyAccounts = selectedData.BankruptcyCase.BankruptcyTracts
                .Where(x => !x.Inactive)
                .SelectMany(tract => tract.BankruptcyPropertyAccounts)
                .Where(x => x.Jurisdiction == jurisdiction);
            foreach (var bankruptcyPropertyAccount in bankruptcyPropertyAccounts)
            {
                var bankruptcyClaimTaxRecords = selectedData.DocumentType.TaxRecordSource
                    .GetBankruptcyTaxRecords(selectedData, bankruptcyPropertyAccount).ToList();
                if (bankruptcyClaimTaxRecords.Any())
                {
                    var estimatedTaxYears = bankruptcyClaimTaxRecords.Where(x => x.IsEstimate).Select(x => x.TaxYear).ToList();
                    var bankruptcyClaim = new BankruptcyClaim
                    {
                        BankruptcyPropertyAccount = bankruptcyPropertyAccount,
                        BankruptcyCaseEvent = bankruptcyCaseEvent,
                        BaseTax = bankruptcyClaimTaxRecords.Sum(x => x.BaseTax),
                        TotalDue = bankruptcyClaimTaxRecords.Sum(x => x.CurrentTotalDue),
                        Claimant = selectedData.Claimants.Single(x => x.Jurisdiction == bankruptcyPropertyAccount.Jurisdiction),
                        YearsDue = bankruptcyClaimTaxRecords.Select(x => x.TaxYear).ToList().GroupNumbersAsText(),
                        EstimatedYears = estimatedTaxYears.Any() ? estimatedTaxYears.GroupNumbersAsText() : ""
                    };
                    _mediator.SaveToSqlServer(bankruptcyClaim);
                }
            }

            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                Claimant = selectedData.Claimant,
                DocumentType = selectedData.DocumentType,
                Result = result.IsSuccess() ? Notification.Empty : Notification.WarningFor("Failed to record {0}", BankruptcyCaseEventType.DocumentCreated.Description)
            };
        }

        private BankruptcyCaseEvent GetBankruptcyCaseEventForClaims(TemplateData templateData, SelectedData selectedData)
        {
            return selectedData.DocumentType == DocumentType.ProofOfClaim
                ? _mediator.Send(new ConvertToBankruptcyCaseEvent.Request(templateData.CreatedBy, templateData.CreateDate, selectedData.BankruptcyCase, BankruptcyCaseEventType.DocumentCreated, selectedData.DocumentType, templateData.IsAmendedProofOfClaim ? "Amended" : "", selectedData.Claimant.Id)).Result
                : _mediator.Send(new ConvertToBankruptcyCaseEvent.Request(templateData.CreatedBy, templateData.CreateDate, selectedData.BankruptcyCase, BankruptcyCaseEventType.DocumentCreated, selectedData.DocumentType, null, selectedData.Claimant.Id)).Result;
        }
    }
}