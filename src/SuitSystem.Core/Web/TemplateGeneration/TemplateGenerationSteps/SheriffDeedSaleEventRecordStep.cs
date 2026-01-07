using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.Converters.Suit;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SheriffDeedSaleEventRecordStep : ISheriffDeedSaleEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SheriffDeedSaleEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();
            var sale = templateData.Sale;
            var tracts = _mediator.Send(new GetAllDeedTracts.Request(sale, selectedData.Tracts)).Result;

            foreach (var tract in tracts)
            {
                var saleEvent = _mediator.Send(new ConvertToSaleEvent.Request(templateData.CreatedBy, templateData.CreateDate, sale, selectedData.DocumentType, tract.Tract.AccountNumber, tract.Tract.Id)).Result;
                var result = _mediator.SaveToSqlServer(saleEvent);
                if (!result.IsSuccess())
                {
                    notification.Add(Notification.WarningFor("Failed to record {0} sale event for Tract: {1}", SaleEventType.DocumentCreated, tract.Tract.AccountNumber));
                }
            }

            return notification;
        }
    }
}