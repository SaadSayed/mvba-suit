using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentGenerator
{
    public interface IDocumentGeneratorForJudgment
    {
        Alert GenerateDocument(TemplateData templateData, Setting setting, IList<Case> cases);
    }
}