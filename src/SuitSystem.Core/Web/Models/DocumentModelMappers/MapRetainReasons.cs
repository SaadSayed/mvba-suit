using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapRetainReasons : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            List<ReasonToRetainForCase> reasonToRetainForCases = source.ReasonToRetainForCases;
            templateAggregateListContainer.RetainReasons = reasonToRetainForCases
                .Select(GetRetainReasonForCase)
                .ToList();
        }

        private static RetainReasonForCase GetRetainReasonForCase(ReasonToRetainForCase x)
        {
            return new RetainReasonForCase
            {
                CaseId = x.CaseId,
                Reason = x.RetainReason.Key
            };
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedReasonToRetain>();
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