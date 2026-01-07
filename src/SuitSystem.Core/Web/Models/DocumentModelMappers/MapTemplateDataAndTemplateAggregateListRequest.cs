using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapTemplateDataAndTemplateAggregateListRequest : INotification
    {
        [DebuggerStepThrough]
        public MapTemplateDataAndTemplateAggregateListRequest(dynamic source, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {
            Source = source;
            TemplateData = templateData;
            TemplateAggregateListContainer = templateAggregateListContainer;
        }

        public dynamic Source { get; }
        public TemplateData TemplateData { get; }
        public TemplateAggregateListContainer TemplateAggregateListContainer { get; }
    }
}