using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class ChangePotentialClaimantsToClaimants : IChangePotentialClaimantsToClaimants
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangePotentialClaimantsToClaimants(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.Empty;
            foreach (var claimant in selectedData.Claimants)
            {
                if (!claimant.IsFullClaimant)
                {
                    claimant.IsFullClaimant = true;
                    notification.Add(_mediator.SaveToSqlServer(claimant).ToNotification());
                }
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification.IsValid ? Notification.Empty : notification
            };
        }
    }
}