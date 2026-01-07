using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SheriffDeedCaseEventRecordStep : ISheriffDeedCaseEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SheriffDeedCaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventType = selectedData.DocumentType.CaseEventTypes.First();
            var sale = templateData.Sale;
            var tracts = _mediator.Send(new GetAllDeedTracts.Request(sale, selectedData.Tracts)).Result;

            foreach (var tract in tracts)
            {
                var messageObject = new UpdateCaseEventRecordAsync.Request
                {
                    CreatedByLoginName = templateData.CreatedBy.LoginName,
                    CreateDate = templateData.CreateDate,
                    CaseId = tract.Tract.Case.Id,
                    CauseNumber = tract.Tract.Case.CauseNumber,
                    CaseEventTypes = new[] { caseEventType.Key },
                    DocumentType = selectedData.DocumentType.Key,
                    Details = $"{tract.Tract.AccountNumber} ({sale.SearchName})",
                    ReferenceId = tract.Id
                };

                _mediator.SendAsync(messageObject);
            }

            return Notification.Empty;
        }
    }
}