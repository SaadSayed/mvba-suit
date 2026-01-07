using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSelectedTractsForSale : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSelectedTractsForSale(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            DocumentSelectionType documentSelectionType = DocumentSelectionType.GetFor(source.DocumentSelectorModel.DocumentSelectionType);
            string sourceId = source.DocumentSelectorModel.Id;
            var id = documentSelectionType.GetIntId(_mediator, sourceId);
            templateAggregateListContainer.SelectedTracts = documentSelectionType.GetSaleTracts(_mediator, id, (bool)source.IncludeWithdrawnTracts).ToList();
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSelectedTractsForSale>();
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch(notification.TemplateData))
            {
                return;
            }

            Map(notification.Source, notification.TemplateAggregateListContainer);
        }
    }
}