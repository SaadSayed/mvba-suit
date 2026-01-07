using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapDocumentCategory : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private static void Map(dynamic source, TemplateData templateData)
        {
            templateData.DocumentCategory = DocumentCategory.GetFor(source.DocumentSelectorModel.DocumentCategory);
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