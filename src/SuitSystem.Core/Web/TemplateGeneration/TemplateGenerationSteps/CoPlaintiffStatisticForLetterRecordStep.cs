using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CoPlaintiffStatisticForLetterRecordStep : ICoPlaintiffStatisticForLetterRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CoPlaintiffStatisticForLetterRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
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
                var statistics = selectedData.DocumentType == DocumentType.PreSuitDemandLetter
                    ? _mediator.Send(new CreateCoPlaintiffStatistics.Request(defendant.Case, selectedData.DocumentType, selectedData.Tracts, defendants, templateData.CreateDate, templateData.CreatedBy, templateData.LetterDate, defendant.GetDemandLetterType(), caseEventTypes)).Result
                    : _mediator.Send(new CreateCoPlaintiffStatistics.Request(defendant.Case, selectedData.DocumentType, selectedData.Tracts, defendants, templateData.CreateDate, templateData.CreatedBy, templateData.LetterDate, caseEventTypes)).Result;

                if (statistics.Select(statistic => _mediator.SaveToSqlServer(statistic)).Any(result => !result.IsSuccess()))
                {
                    return new List<DocumentGenerationStepResult>
                    {
                        new DocumentGenerationStepResult
                        {
                            Case = selectedData.Case,
                            Defendants = selectedData.Defendants,
                            DocumentType = selectedData.DocumentType,
                            Result = Notification.WarningFor("failed to save co-plaintiff statistics for Case " + selectedData.Case.GetCaseNumber())
                        }
                    };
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