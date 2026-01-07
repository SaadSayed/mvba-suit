using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment : IVerifyThatJudgmentTypeIsValidToGenerateAbstractOfJudgment
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "Cannot be generated for {0}";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var @case = selectedData.Case;
            var documentGenerationStepResult = new DocumentGenerationStepResult();
            documentGenerationStepResult.Case = @case;
            documentGenerationStepResult.DocumentType = selectedData.DocumentType;
            if (@case.JudgmentType is null)
            {
                documentGenerationStepResult.Result = Notification.ErrorFor("Judgment Type has not been set on the Case");
            }
            else if (@case.JudgmentType == JudgmentType.TakeNothingJudgment || (@case.JudgmentType == JudgmentType.CourtCostsJudgment && (@case.FilingCounty?.Name ?? "") != "Bastrop"))
            {
                documentGenerationStepResult.Result = Notification.ErrorFor(Message, @case.JudgmentType.Description);
            }
            else
            {
                documentGenerationStepResult.Result = Notification.Empty;
            }

            return documentGenerationStepResult;
        }
    }
}