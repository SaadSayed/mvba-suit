using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.Converters.Common
{
    public interface ITemplateDataMapper
    {
        void Map<TSource>(TSource source, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer);
    }
}