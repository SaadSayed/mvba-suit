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
    public class NoticeOfSaleCoverLetterCaseEventRecordStep : INoticeOfSaleCoverLetterCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NoticeOfSaleCoverLetterCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventType = selectedData.DocumentType.CaseEventTypes.First();
            var sale = templateData.Sale;

            foreach (var defendant in selectedData.Defendants)
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = defendant.Case.Id,
                    CauseNumber = defendant.Case.CauseNumber,
                    CaseEventTypes = new[] { caseEventType.Key },
                    DocumentType = selectedData.DocumentType.Key,
                    Details = $"{defendant.Name} ({sale.SearchName})",
                    ReferenceId = sale.Id
                };

                _mediator.SendAsync(messageObject);
            }

            return Notification.Empty;
        }
    }
}