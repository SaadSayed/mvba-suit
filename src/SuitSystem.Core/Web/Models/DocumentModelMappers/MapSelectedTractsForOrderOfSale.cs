using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSelectedTractsForOrderOfSale : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSelectedTractsForOrderOfSale(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            DocumentSelectionType documentSelectionType = DocumentSelectionType.GetFor(source.DocumentSelectorModel.DocumentSelectionType);
            if (documentSelectionType == DocumentSelectionType.Sale)
            {
                string sourceId = source.DocumentSelectorModel.Id;
                var id = documentSelectionType.GetIntId(_mediator, sourceId);
                templateAggregateListContainer.SelectedTracts = documentSelectionType
                    .GetOrderOfSaleTracts(_mediator, id, (bool)source.IncludeWithdrawnTracts)
                    .ToList();
                return;
            }

            templateAggregateListContainer.SelectedTracts = _repository.GetAll(new GetMultipleDomainEntitiesById<Tract>(source.SelectedTracts));
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSelectedTractsForOrderOfSale>();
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