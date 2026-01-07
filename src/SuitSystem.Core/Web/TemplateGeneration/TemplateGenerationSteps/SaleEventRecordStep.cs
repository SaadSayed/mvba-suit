using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.Converters.Suit;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SaleEventRecordStep : ISaleEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaleEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var saleEvent = _mediator.Send(new ConvertToSaleEvent.Request(templateData.CreatedBy, templateData.CreateDate, templateData.Sale, selectedData.DocumentType)).Result;
            var result = _mediator.SaveToSqlServer(saleEvent);
            if (!result.IsSuccess())
            {
                return Notification.WarningFor("Failed to record {0}", SaleEventType.DocumentCreated);
            }

            return Notification.Empty;
        }
    }
}