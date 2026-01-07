using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    public interface IDocumentGeneratorForDefendantsAndAttorneys
    {
        IList<DocumentGenerationStepResult> GenerateDocuments(TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer);
    }
}