using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CoPlaintiffStatisticForNonLetterRecordStep : ICoPlaintiffStatisticForNonLetterRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CoPlaintiffStatisticForNonLetterRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var caseEventTypes = selectedData.DocumentType.CaseEventTypes;

            var statistics = _mediator.Send(new CreateCoPlaintiffStatistics.Request(
                selectedData.Case,
                selectedData.DocumentType,
                selectedData.Tracts,
                selectedData.Defendants,
                templateData.CreateDate,
                templateData.CreatedBy,
                null,
                caseEventTypes)).Result;
            if (statistics.Select(statistic => _mediator.SaveToSqlServer(statistic)).Any(result => !result.IsSuccess()))
            {
                return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.WarningFor("failed to save co-plaintiff statistics for Case " + selectedData.Case.GetCaseNumber())
                };
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = Notification.Empty
            };
        }
    }
}