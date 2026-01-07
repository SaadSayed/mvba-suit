using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapCreateDate : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapCreateDate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(TemplateData templateData)
        {
            templateData.CreateDate = _mediator.CurrentDateTime();
        }

        private static bool IsMatch()
        {
            return true;
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch())
            {
                return;
            }

            Map(notification.TemplateData);
        }
    }
}