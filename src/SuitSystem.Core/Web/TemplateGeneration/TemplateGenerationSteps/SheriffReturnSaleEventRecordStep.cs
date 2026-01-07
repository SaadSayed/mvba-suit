using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.Converters.Suit;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SheriffReturnSaleEventRecordStep : ISheriffReturnSaleEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SheriffReturnSaleEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.Empty;
            var sale = templateData.Sale;
            if (sale is null)
            {
                return notification;
            }

            var saleCases = _mediator.Send(new GetSaleCases.Request(sale, selectedData.Tracts)).Result;
            foreach (var @case in saleCases)
            {
                var saleEvent = _mediator.Send(new ConvertToSaleEvent.Request(templateData.CreatedBy, templateData.CreateDate, sale, selectedData.DocumentType, @case.GetCaseNumber(), @case.Id)).Result;
                var result = _mediator.SaveToSqlServer(saleEvent);
                if (!result.IsSuccess())
                {
                    notification.Add(Notification.WarningFor("Failed to record {0} sale event for Case: {1}", SaleEventType.DocumentCreated, @case.GetCaseNumber()));
                }
            }

            return notification;
        }
    }
}