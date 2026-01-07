using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapCreatedBy : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapCreatedBy(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void Map(TemplateData templateData)
        {
            templateData.CreatedBy = _mediator.CurrentUser();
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