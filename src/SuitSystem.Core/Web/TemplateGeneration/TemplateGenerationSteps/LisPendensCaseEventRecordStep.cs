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
    public class LisPendensCaseEventRecordStep : ILisPendensCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LisPendensCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventType = selectedData.DocumentType.CaseEventTypes.First();
            foreach (var tract in selectedData.Tracts)
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = selectedData.Case.Id,
                    CauseNumber = selectedData.Case.CauseNumber,
                    CaseEventTypes = new[] { caseEventType.Key },
                    DocumentType = selectedData.DocumentType.Key,
                    Details = tract.AccountNumber,
                    ReferenceId = tract.Id
                };

                _mediator.SendAsync(messageObject);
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