using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSeizureDayMonthYear : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateData templateData)
        {
            templateData.SeizureDay = source.SeizureDay;
            templateData.SeizureMonth = source.SeizureMonth;
            templateData.SeizureYear = source.SeizureYear;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSeizureDayMonthYear>();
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