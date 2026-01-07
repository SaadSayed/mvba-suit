using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CaseEventRecordForLetterStep : ICaseEventRecordForLetterStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventRecordForLetterStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            foreach (var defendant in selectedData.Defendants.Union(selectedData.CaseAttorneys.SelectMany(x => x.Defendants)))
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = defendant.Case.Id,
                    CauseNumber = defendant.Case.CauseNumber,
                    CaseEventTypes = selectedData.DocumentType.CaseEventTypes.Select(x => x.Key).ToArray(),
                    DocumentType = selectedData.DocumentType.Key,
                    Details = defendant.Name,
                    ReferenceId = defendant.Id
                };

                _mediator.SendAsync(messageObject);

                yield return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Defendants = new List<Defendant>
                    {
                        defendant
                    },
                    Result = Notification.Empty
                };
            }
        }
    }
}