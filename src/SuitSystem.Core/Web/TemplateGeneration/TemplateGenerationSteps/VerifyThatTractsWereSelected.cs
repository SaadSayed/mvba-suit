using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatTractsWereSelected : IVerifyThatTractsWereSelected
    {
        public const string Message = "Tracts were not selected.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = (selectedData.Tracts is null || selectedData.Tracts.Count == 0)
                    ? Notification.WarningFor(Message)
                    : Notification.Empty
            };
        }
    }
}