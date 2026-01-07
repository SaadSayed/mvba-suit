using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapDocumentSelectionType : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateData templateData)
        {
            templateData.DocumentSelectionType = source.DocumentSelectorModel.DocumentSelectionType;
        }

        private static bool IsMatch()
        {
            return true;
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch())
            {
                return;
            }

            Map(notification.Source, notification.TemplateData);
        }
    }
}