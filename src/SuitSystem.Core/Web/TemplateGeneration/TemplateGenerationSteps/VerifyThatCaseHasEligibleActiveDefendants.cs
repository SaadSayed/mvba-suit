using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatCaseHasEligibleActiveDefendants : IVerifyThatCaseHasEligibleActiveDefendants
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "No active personal liability or no personal liability defendants.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var anyDefendants = selectedData.Case.ActiveDefendants
                .Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability)
                .Where(x => x.HasMailingAddress || x.HasServiceAddress)
                .Any(x => x.ServiceType != ServiceType.CitationByPosting || x.ServiceType != ServiceType.CitationByPublication);

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = anyDefendants
                    ? Notification.Empty
                    : Notification.ErrorFor(Message)
            };
        }
    }
}