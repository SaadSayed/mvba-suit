using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class StatisticForLetterRecordStep : IStatisticForLetterRecordStep
    {
        private readonly IStatisticCreator _statisticCreator;

        [System.Diagnostics.DebuggerStepThrough]
        public StatisticForLetterRecordStep(
            IStatisticCreator statisticCreator)
        {
            _statisticCreator = statisticCreator;
        }

        public IEnumerable<DocumentGenerationStepResult> Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventTypes = selectedData.DocumentType.CaseEventTypes;

// ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var defendant in selectedData.Defendants.Union(selectedData.CaseAttorneys.SelectMany(x => x.Defendants)))
            {
                var defendants = new List<Defendant>
                {
                    defendant
                };
                if (selectedData.DocumentType == DocumentType.PreSuitDemandLetter)
                {
                    _statisticCreator.CreateStatistics(defendant.Case, defendant.GetDemandLetterType(), selectedData.DocumentType, selectedData.Tracts, defendants, templateData.SigningAttorney, templateData.CreateDate, templateData.CreatedBy, templateData.LetterDate, caseEventTypes);
                }
                else
                {
                    _statisticCreator.CreateStatistics(defendant.Case, selectedData.DocumentType, selectedData.Tracts, defendants, templateData.SigningAttorney, templateData.CreateDate, templateData.CreatedBy, templateData.LetterDate, caseEventTypes);
                }
            }

            return new List<DocumentGenerationStepResult>
            {
                new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    Defendants = selectedData.Defendants,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.Empty
                }
            };
        }
    }
}