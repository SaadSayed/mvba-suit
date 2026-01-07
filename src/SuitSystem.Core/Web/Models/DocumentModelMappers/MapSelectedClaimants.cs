using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSelectedClaimants : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSelectedClaimants(
            IRepository repository)
        {
            _repository = repository;
        }

        private void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            var claimants = _repository.GetAll(new GetMultipleDomainEntitiesById<Claimant>(source.SelectedClaimants));
            templateAggregateListContainer.SelectedClaimants = claimants
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.Jurisdiction.ContractSortName)
                .ToList();
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSelectedClaimants>();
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