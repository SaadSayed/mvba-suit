using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    public interface IDocumentGeneratorForCases
    {
        Alert GenerateDocument(IList<Case> cases, TemplateData templateData);
        IList<DocumentGenerationStepResult> GenerateDocuments(IList<Case> cases, TemplateData templateData, TemplateAggregateListContainer templateAggregateListContainer);
    }
}