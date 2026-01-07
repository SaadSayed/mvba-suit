using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasTracts : IVerifyThatCaseHasTracts
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No Tracts.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.Tracts.Count == 0
                    ? Notification.ErrorFor(Message)
                    : Notification.Empty
            };
        }
    }
}