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
    public class NoticeOfSaleCoverLetterSaleEventRecordStep : INoticeOfSaleCoverLetterSaleEventRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NoticeOfSaleCoverLetterSaleEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = Notification.Empty;
            var sale = templateData.Sale;

            if (!(sale is null))
            {
                foreach (var defendant in selectedData.Defendants)
                {
                    var saleEvent = _mediator.Send(new ConvertToSaleEvent.Request(templateData.CreatedBy, templateData.CreateDate, sale, selectedData.DocumentType, defendant.Name, defendant.Id)).Result;
                    var result = _mediator.SaveToSqlServer(saleEvent);
                    if (!result.IsSuccess())
                    {
                        notification.Add(Notification.WarningFor("Failed to record {0} sale event for Defendant: {1}", SaleEventType.DocumentCreated, defendant.Name));
                    }
                }
            }

            return notification;
        }
    }
}