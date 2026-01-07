using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSale : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSale(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateData templateData)
        {
            DocumentSelectionType documentSelectionType = DocumentSelectionType.GetFor(source.DocumentSelectorModel.DocumentSelectionType);
            if (documentSelectionType == DocumentSelectionType.Sale)
            {
                string sourceId = source.DocumentSelectorModel.Id;
                var id = documentSelectionType.GetIntId(_mediator, sourceId);
                templateData.Sale = _mediator.TryGetSale(id);
            }
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSale>();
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