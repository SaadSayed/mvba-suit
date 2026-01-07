using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatJudgmentTypeIsSet : IVerifyThatJudgmentTypeIsSet
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "Judgment Type has not been set on the Case.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var documentGenerationStepResult = new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.JudgmentType is null ? Notification.ErrorFor(Message) : Notification.Empty
            };
            return documentGenerationStepResult;
        }
    }
}