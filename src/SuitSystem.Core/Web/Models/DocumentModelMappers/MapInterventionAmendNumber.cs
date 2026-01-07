using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapInterventionAmendNumber : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        public static void Map(dynamic source, TemplateData templateData)
        {
            int amendNumber = source.InterventionAmendNumber;
            templateData.InterventionAmendNumber = amendNumber < 0 ? 0 : amendNumber;

            if (source is IHaveInterventionAmendNumber s)
            {
                if (!(s.InterventionAmendNumbers is null))
                {
                    templateData.InterventionAmendNumbers = s.InterventionAmendNumbers.Select(x => x < 0 ? 0 : x).ToList();
                }
            }
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedInterventionAmendNumber>();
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