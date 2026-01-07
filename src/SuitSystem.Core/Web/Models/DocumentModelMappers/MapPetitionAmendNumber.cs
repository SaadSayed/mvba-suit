using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapPetitionAmendNumber : MediatR.NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        public static void Map(dynamic source, TemplateData templateData)
        {
            int amendNumber = source.PetitionAmendNumber;
            templateData.PetitionAmendNumber = amendNumber < 0 ? 0 : amendNumber;

            if (source is IHavePetitionAmendNumber s)
            {
                if (!(s.PetitionAmendNumbers is null))
                {
                    templateData.PetitionAmendNumbers = s.PetitionAmendNumbers.Select(x => x < 0 ? 0 : x).ToList();
                }
            }
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedPetitionAmendNumber>();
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