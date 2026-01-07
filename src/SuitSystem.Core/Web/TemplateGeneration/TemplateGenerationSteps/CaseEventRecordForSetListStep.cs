using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CaseEventRecordForSetListStep : ICaseEventRecordForSetListStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventRecordForSetListStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(DocumentType documentType, TemplateData templateData, Setting setting, IEnumerable<Case> cases)
        {
            foreach (var @case in cases.Where(x => !(x.JudgmentType is null)))
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = @case.Id,
                    CauseNumber = @case.CauseNumber,
                    CaseEventTypes = new[] { SuitCaseEventType.DocumentCreated.Key },
                    DocumentType = DocumentType.SetList.Key,
                    Details = setting.SearchName,
                    ReferenceId = setting.Id
                };

                _mediator.SendAsync(messageObject);
            }

            return Notification.Empty;
        }
    }
}