using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.DocumentModelMappers;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Models.Converters.Common
{
    [UsedImplicitly]
    public class TemplateDataMapper : ITemplateDataMapper
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TemplateDataMapper(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public void Map<TSource>(TSource source, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer)
        {
            var s = (dynamic)source;
            string documentTypes = s.DocumentTypes;
            templateData.DocumentTypes = documentTypes is null ? new List<DocumentType>() : documentTypes.Split('/').Select(DocumentType.GetFor).ToList();

            // if this throws an exception you probably need to add the field the mapper is
            // trying to use to your Model object
            _mediator.Publish(new MapTemplateDataAndTemplateAggregateListRequest(s, templateData, templateAggregateListContainer)).Wait();
        }
    }
}