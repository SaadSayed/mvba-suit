using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasPlaintiffs : IVerifyThatCaseHasPlaintiffs
    {
        public const string Message = "No Plaintiffs.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.Plaintiffs.Count == 0
                    ? Notification.ErrorFor(Message)
                    : Notification.Empty
            };
        }
    }

    [UsedImplicitly]
    public class VerifyThatCaseHasIntervenors : IVerifyThatCaseHasIntervenors
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No Client Intervenors.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.Intervenors.Any(x => x.ClientType == ClientType.MvbaClient)
                    ? Notification.Empty
                    : Notification.ErrorFor(Message)
            };
        }
    }

    [UsedImplicitly]
    public class VerifyThatCaseIsNotIntervention : IVerifyThatCaseIsNotIntervention
    {
        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.SuitType == SuitType.Intervention
                    ? Notification.ErrorFor(GetMessage(selectedData.DocumentType.Description))
                    : Notification.Empty
            };
        }

        public static string GetMessage(string documentType)
        {
            return $"A {documentType} cannot be generated for an Intervention case.";
        }
    }
}