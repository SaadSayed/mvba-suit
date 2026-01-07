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
    public sealed class MapSelectedDefendantsForCitationByPosting : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSelectedDefendantsForCitationByPosting(
            IRepository repository)
        {
            _repository = repository;
        }

        private void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            templateAggregateListContainer.CitationsByPostingFor = _repository.GetAll(new GetMultipleDomainEntitiesById<Defendant>(source.CitationsByPostingFor));
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSelectedDefendantsForCitationByPosting>();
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