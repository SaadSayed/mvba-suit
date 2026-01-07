using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SendLastActionStep : ISendLastActionStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SendLastActionStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var @case = selectedData.Case;
            var caseEvent = @case.CaseHistory.OrderBy(x => x.CreateDate).LastOrDefault(x => x.Document == selectedData.DocumentType);
            if (!(caseEvent is null))
            {
                caseEvent.LastActionMessage = $"{caseEvent.Event.GetCaseEventDescription(selectedData.DocumentType ?? DocumentType.None, null, @case.SuitType, @case.JudgmentType)} ({@case.GetCaseNumber()})";

                var suitLastActions = _mediator.Send(new GetSuitCaseLastActionsForCaseEvent.Request(@case, caseEvent)).Result;
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(templateData.CreatedBy.LoginName, suitLastActions)).Wait();
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = Notification.Empty
            };
        }
    }
}