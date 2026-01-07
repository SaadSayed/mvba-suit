using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasActiveDefendantsCitedByPostingOrPublication : IVerifyThatCaseHasActiveDefendantsCitedByPostingOrPublication
    {
        public const string Message = "No active Defendants cited by Posting or Publication.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = !selectedData.Case.ActiveDefendants.Any(x => x.ServiceType == ServiceType.CitationByPublication || x.ServiceType == ServiceType.CitationByPosting)
                    ? Notification.WarningFor(Message)
                    : Notification.Empty
            };
        }
    }
}