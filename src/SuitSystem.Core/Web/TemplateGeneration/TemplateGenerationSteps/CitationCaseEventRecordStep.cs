using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CitationCaseEventRecordStep : ICitationCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CitationCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventType = selectedData.DocumentType.CaseEventTypes.First();
            foreach (var defendant in selectedData.Defendants)
            {
                var citation = defendant.CitationHistory.OrderByDescending(x => x.CitationDate).FirstOrDefault();

                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = selectedData.Case.Id,
                    CauseNumber = selectedData.Case.CauseNumber,
                    CaseEventTypes = new[] { caseEventType.Key },
                    DocumentType = selectedData.DocumentType.Key,
                    Details = defendant.Name,
                    ReferenceId = citation?.Id
                };

                // _mediator.Send(messageObject); // don't do it now b/c downstream does lookup on user and gets "looks like you are calling ... in a loop" error
                _mediator.SendAsync(messageObject, runAfter:_mediator.CurrentDateTime().AddMinutes(1)); // async only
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