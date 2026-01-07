using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasActiveTracts : IVerifyThatCaseHasActiveTracts
    {
        public const string Message = "No active Tracts.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = !selectedData.Case.ActiveTracts.Any()
                    ? Notification.ErrorFor(Message)
                    : Notification.Empty
            };
        }
    }
}