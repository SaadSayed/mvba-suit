using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit : IVerifyThatRightJudgmentTypeIsSetForCertifiedTaxAffidavit
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "Cannot be generated for {0}";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var judgmentType = selectedData.Case.JudgmentType;
            var documentType = selectedData.DocumentType;
            var documentGenerationStepResult = new DocumentGenerationStepResult();
            documentGenerationStepResult.Case = selectedData.Case;
            documentGenerationStepResult.DocumentType = documentType;
            if (documentType == DocumentType.CertifiedTaxAffidavit &&
                (judgmentType == JudgmentType.CourtCostsJudgment || judgmentType == JudgmentType.TakeNothingJudgment))
            {
                documentGenerationStepResult.Result = Notification.ErrorFor(Message, !(judgmentType is null) ? judgmentType.Description : "Judgment Type");
            }
            else
            {
                documentGenerationStepResult.Result = Notification.Empty;
            }

            return documentGenerationStepResult;
        }
    }
}