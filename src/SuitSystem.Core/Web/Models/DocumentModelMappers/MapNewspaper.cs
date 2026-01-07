using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapNewspaper : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapNewspaper(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateData templateData)
        {
            var newspaperId = (int)source.Newspaper;
            templateData.Newspaper = newspaperId > 0 ? _mediator.GetNewspaper(newspaperId) : null;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedNewspaper>();
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch(notification.TemplateData))
            {
                return;
            }

            Map(notification.Source, notification.TemplateData);
        }
    }
}