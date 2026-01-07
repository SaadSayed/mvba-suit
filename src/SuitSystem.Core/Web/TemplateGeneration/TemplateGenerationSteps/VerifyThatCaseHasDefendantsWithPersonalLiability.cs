using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasDefendantsWithPersonalLiability : IVerifyThatCaseHasDefendantsWithPersonalLiability
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No Defendants with Personal Liability.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var @case = selectedData.Case;
            return new DocumentGenerationStepResult
            {
                Case = @case,
                DocumentType = selectedData.DocumentType,
                Result = @case.ActiveDefendants.Any(x => x.Capacity == Capacity.PersonalLiability)
                    ? Notification.Empty
                    : Notification.ErrorFor(Message)
            };
        }
    }
}