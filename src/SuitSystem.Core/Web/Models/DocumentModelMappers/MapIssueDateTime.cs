using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapIssueDateTime : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateData templateData)
        {
            templateData.IssueDay = source.IssueDay;
            templateData.IssueMonth = source.IssueMonth;
            templateData.IssueYear = source.IssueYear;
            templateData.IssueTime = source.IssueTime;
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedIssueDateTime>();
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