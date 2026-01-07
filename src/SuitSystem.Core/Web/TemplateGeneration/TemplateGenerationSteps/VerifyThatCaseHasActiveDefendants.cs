using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasActiveDefendants : IVerifyThatCaseHasActiveDefendants
    {
        public const string CourtCostsJudgmentMessage = "No defendants with capacity personal liabilty.";
        public const string Message = "No active defendants.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var anyDefendants = selectedData.DocumentType == DocumentType.CourtCostsJudgment ? selectedData.Case.ActiveDefendants.Any(x => x.Capacity == Capacity.PersonalLiability) : selectedData.Case.ActiveDefendants.Any();
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = anyDefendants
                    ? Notification.Empty
                    : selectedData.DocumentType == DocumentType.CourtCostsJudgment
                        ? Notification.ErrorFor(CourtCostsJudgmentMessage)
                        : Notification.ErrorFor(Message)
            };
        }
    }
}