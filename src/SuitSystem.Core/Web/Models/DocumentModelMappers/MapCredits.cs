using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapCredits : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        public static void Map(dynamic source, TemplateAggregateListContainer templateAggregateListContainer)
        {
            List<JSON.CreditsForCase> creditsForCases = source.CreditsForCases;
            templateAggregateListContainer.CreditsForCases = creditsForCases
                .Select(GetCreditsForCase)
                .ToList();
        }

        private static CreditsForCase GetCreditsForCase(JSON.CreditsForCase x)
        {
            return new CreditsForCase
            {
                CaseId = x.CaseId,
                Credits = x.Credits
            };
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedCredits>();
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