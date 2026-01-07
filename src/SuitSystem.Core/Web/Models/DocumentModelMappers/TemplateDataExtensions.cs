using System.Linq;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    public static class TemplateDataExtensions
    {
        public static bool AnyRequestedDocumentTypeNeeds<TInterfaceType>(this TemplateData templateData)
        {
            return templateData.DocumentTypes
                .Where(x => !(x is null))
                .SelectMany(x => x.TemplateDataMappingSteps)
                .Any(x => x == typeof(TInterfaceType));
        }
    }
}