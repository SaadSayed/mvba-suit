using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSaleOfficerAndDeputy : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSaleOfficerAndDeputy(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateData templateData)
        {
            int saleOfficerId = source.SaleOfficerId;
            templateData.SaleOfficer = saleOfficerId > 0 ? _mediator.GetLawOfficer(saleOfficerId) : null;
            templateData.DeputySaleOfficer = source.DeputySaleOfficer;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSaleOfficerAndDeputy>();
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