using System.Collections.Generic;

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
    public class CaseEventRecordForCauseListStep : ICaseEventRecordForCauseListStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventRecordForCauseListStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(DocumentType documentType, TemplateData templateData, IEnumerable<Case> cases)
        {
            foreach (var @case in cases)
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = @case.Id,
                    CauseNumber = @case.CauseNumber,
                    CaseEventTypes = new[] { SuitCaseEventType.DocumentCreated.Key },
                    DocumentType = DocumentType.CauseList.Key
                };

                _mediator.SendAsync(messageObject);
            }

            return Notification.Empty;
        }
    }
}