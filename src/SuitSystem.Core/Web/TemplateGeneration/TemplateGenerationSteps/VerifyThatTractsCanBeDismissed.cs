using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatTractsCanBeDismissed : IVerifyThatTractsCanBeDismissed
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyThatTractsCanBeDismissed(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();
            foreach (var tract in selectedData.Tracts)
            {
                var canBeDismissed = _mediator.Send(new GetCanDismissTract.Request(tract)).Result;
                notification.Add(canBeDismissed.ToNotification());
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