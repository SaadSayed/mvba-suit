using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.PostDocumentGenerationEvents;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CaseEventRecordStepForSale : ICaseEventRecordStepForSale
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseEventRecordStepForSale(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var sale = templateData.Sale;
            if (!(sale is null))
            {
                foreach (var @case in _mediator.Send(new GetSaleCases.Request(sale, selectedData.Tracts)).Result)
                {
                    var messageObject = new UpdateCaseEventRecordAsync.Request
                    {
                        CreatedByLoginName = templateData.CreatedBy.LoginName,
                        CreateDate = templateData.CreateDate,
                        CaseId = @case.Id,
                        CauseNumber = @case.CauseNumber,
                        CaseEventTypes = selectedData.DocumentType.CaseEventTypes.Select(x => x.Key).ToArray(),
                        DocumentType = selectedData.DocumentType.Key,
                        Details = sale.SearchName,
                        ReferenceId = sale.Id
                    };

                    _mediator.SendAsync(messageObject);
                }
            }

            return Notification.Empty;
        }
    }
}