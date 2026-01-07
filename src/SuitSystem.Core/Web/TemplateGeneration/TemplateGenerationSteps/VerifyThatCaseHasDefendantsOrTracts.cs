using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasDefendantsOrTracts : IVerifyThatCaseHasDefendantsOrTracts
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No Defendants or Tracts.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.Defendants.Count == 0 &&
                         selectedData.Case.Tracts.Count == 0
                    ? Notification.ErrorFor(Message)
                    : Notification.Empty
            };
        }
    }
}