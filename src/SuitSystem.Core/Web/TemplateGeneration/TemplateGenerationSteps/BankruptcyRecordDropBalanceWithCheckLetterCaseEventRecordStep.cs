using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class BankruptcyRecordDropBalanceWithCheckLetterCaseEventRecordStep : IBankruptcyRecordDropBalanceWithCheckLetterCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyRecordDropBalanceWithCheckLetterCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();
            foreach (var claimant in !(selectedData.Claimant is null) ? new[] { selectedData.Claimant } : selectedData.Claimants)
            {
                var @for = !string.IsNullOrEmpty(templateData.CheckNumber) || templateData.CheckAmount.HasValue || !string.IsNullOrEmpty(templateData.TaxYears)
                    ? $"{claimant.Name} (CK# {templateData.CheckNumber} - {templateData.CheckAmount.FormatAsDollarValue()}) Tax Years: {templateData.TaxYears}"
                    : claimant.Name;
                var bankruptcyCaseEvent = _mediator.Send(new ConvertToBankruptcyCaseEvent.Request(templateData.CreatedBy, templateData.CreateDate, selectedData.BankruptcyCase, BankruptcyCaseEventType.DocumentCreated, selectedData.DocumentType, @for, claimant.Id)).Result;
                var result = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
                }
            }

            return new DocumentGenerationStepResult
            {
                BankruptcyCase = selectedData.BankruptcyCase,
                Claimant = selectedData.Claimant,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}