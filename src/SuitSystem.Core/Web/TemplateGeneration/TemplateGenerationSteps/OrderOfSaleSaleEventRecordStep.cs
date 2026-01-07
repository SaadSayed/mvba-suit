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
    public class OrderOfSaleSaleEventRecordStep : IOrderOfSaleSaleEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public OrderOfSaleSaleEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.Empty;
            var sale = templateData.Sale;
            if (!(sale is null))
            {
                var cases = _mediator.Send(new GetSaleCases.Request(sale, selectedData.Tracts)).Result;
                foreach (var @case in cases)
                {
                    var saleEvent = _mediator.Send(new ConvertToSaleEvent.Request(templateData.CreatedBy, templateData.CreateDate, sale, selectedData.DocumentType, @case.GetCaseNumber(), @case.Id)).Result;
                    var result = _mediator.SaveToSqlServer(saleEvent);
                    if (!result.IsSuccess())
                    {
                        notification.Add(Notification.WarningFor("Failed to record {0} sale event for Case: {1}", SaleEventType.DocumentCreated, @case.GetCaseNumber()));
                    }
                }
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}