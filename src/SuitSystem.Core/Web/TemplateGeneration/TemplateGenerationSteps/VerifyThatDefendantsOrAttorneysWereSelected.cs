using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatDefendantsOrAttorneysWereSelected : IVerifyThatDefendantsOrAttorneysWereSelected
    {
        public const string Message = "Defendants or Attorneys were not selected.";

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    Defendants = selectedData.Defendants,
                    DocumentType = selectedData.DocumentType,
                    Result = (selectedData.Defendants is null || selectedData.Defendants.Count == 0) &&
                             (selectedData.CaseAttorneys is null || selectedData.CaseAttorneys.Count == 0)
                        ? Notification.ErrorFor(Message)
                        : Notification.Empty
                }
            };
        }
    }
}