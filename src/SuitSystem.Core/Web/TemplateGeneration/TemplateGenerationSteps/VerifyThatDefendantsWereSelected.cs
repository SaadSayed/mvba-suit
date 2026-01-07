using System.Collections.Generic;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class VerifyThatDefendantsWereSelectedWithWarning : IVerifyThatDefendantsWereSelected
    {
        public const string Message = "Defendants were not selected.";

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = (selectedData.Defendants is null || selectedData.Defendants.Count == 0)
                    ? Notification.WarningFor(Message)
                    : Notification.Empty
            };
        }
    }

    [UsedImplicitly]
    public class VerifyThatDefendantsWereSelected : IVerifyThatDefendantsAndAttorneysWereSelected
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "Defendants were not selected.";

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = (selectedData.Defendants is null || selectedData.Defendants.Count == 0)
                        ? Notification.WarningFor(Message)
                        : Notification.Empty
                }
            };
        }
    }

    [UsedImplicitly]
    public class VerifyThatWaiverOfServiceDefendantsWereSelected : IVerifyThatWaiverOfServiceDefendantsWereSelected
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string Message = "Defendants were not selected.";

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    Defendants = selectedData.DefendantsForWaiverOfService,
                    DocumentType = selectedData.DocumentType,
                    Result = (selectedData.DefendantsForWaiverOfService is null || selectedData.DefendantsForWaiverOfService.Count == 0)
                        ? Notification.ErrorFor(Message)
                        : Notification.Empty
                }
            };
        }
    }
}