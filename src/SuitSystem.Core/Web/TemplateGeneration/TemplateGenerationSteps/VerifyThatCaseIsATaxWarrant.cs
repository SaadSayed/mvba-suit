using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseIsATaxWarrant : IVerifyThatCaseIsATaxWarrant
    {
        public const string Message = "Only applies to Tax Warrants.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var isTaxWarrant = selectedData.Case.SuitType == SuitType.TaxWarrant;
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = isTaxWarrant
                    ? Notification.Empty
                    : Notification.ErrorFor(Message)
            };
        }
    }
}