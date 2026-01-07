using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSecondaryAttorney : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSecondaryAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateData templateData)
        {
            var attorneyId = (int)source.SecondaryAttorney;
            templateData.SecondaryAttorney = attorneyId > 0 ? _mediator.GetAttorney(attorneyId) : null;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSecondaryAttorney>();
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