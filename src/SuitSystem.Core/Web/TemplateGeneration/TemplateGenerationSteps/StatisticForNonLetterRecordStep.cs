using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class StatisticForNonLetterRecordStep : IStatisticForNonLetterRecordStep
    {
        private readonly IStatisticCreator _statisticCreator;

        [System.Diagnostics.DebuggerStepThrough]
        public StatisticForNonLetterRecordStep(
            IStatisticCreator statisticCreator)
        {
            _statisticCreator = statisticCreator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventTypes = selectedData.DocumentType.CaseEventTypes;

            _statisticCreator.CreateStatistics(
                selectedData.Case,
                selectedData.DocumentType,
                selectedData.Tracts,
                selectedData.Defendants,
                templateData.SigningAttorney,
                templateData.CreateDate,
                templateData.CreatedBy,
                null,
                caseEventTypes);
            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = Notification.Empty
            };
        }
    }
}