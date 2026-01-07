using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class BankruptcyRecordClaimantCaseEventRecordStep : IBankruptcyRecordClaimantCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyRecordClaimantCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var bankruptcyCaseEvent = _mediator.Send(new ConvertToBankruptcyCaseEvent.Request(templateData.CreatedBy, templateData.CreateDate, selectedData.BankruptcyCase, BankruptcyCaseEventType.DocumentCreated, selectedData.DocumentType, selectedData.Claimant.Name, selectedData.Claimant.Id)).Result;
            var result = _mediator.SaveToSqlServer(bankruptcyCaseEvent);

            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                Claimant = selectedData.Claimant,
                DocumentType = selectedData.DocumentType,
                Result = result.IsSuccess() ? Notification.Empty : Notification.WarningFor("Failed to record {0}", BankruptcyCaseEventType.DocumentCreated.Description)
            };
        }
    }
}