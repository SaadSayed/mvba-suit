using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class UpdateInterventionAmendNumberStep : IUpdateInterventionAmendNumberStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateInterventionAmendNumberStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.InfoFor("Not an amended petition/intervention");

            var @case = selectedData.Case;
            if (selectedData.GenerateAll)
            {
                if (@case.FileDate.HasValue)
                {
                    @case.InterventionAmendNumber += 1;
                    notification = _mediator.SaveToSqlServer(@case).ToNotification();
                }
            }
            else if (@case.InterventionAmendNumber != templateData.InterventionAmendNumber)
            {
                @case.InterventionAmendNumber = templateData.InterventionAmendNumber;
                notification = _mediator.SaveToSqlServer(@case).ToNotification();
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}