using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapDeadlineDate : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        public static void Map(dynamic source, TemplateData templateData)
        {
            templateData.DeadlineDate = source.DeadlineDate;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedDeadlineDate>();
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