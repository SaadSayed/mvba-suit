using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasActiveDefendantsCitedByPublication : IVerifyThatCaseHasActiveDefendantsCitedByPublication
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No active Defendants cited by Publication.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = selectedData.Case.ActiveDefendants.All(x => x.ServiceType != ServiceType.CitationByPublication)
                    ? Notification.ErrorFor(Message)
                    : Notification.Empty
            };
        }
    }
}