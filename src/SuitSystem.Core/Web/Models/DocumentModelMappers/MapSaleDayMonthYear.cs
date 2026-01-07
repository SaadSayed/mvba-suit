using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSaleDayMonthYear : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateData templateData)
        {
            templateData.SaleDay = source.SaleDay;
            templateData.SaleMonth = source.SaleMonth;
            templateData.SaleYear = source.SaleYear;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSaleDayMonthYear>();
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