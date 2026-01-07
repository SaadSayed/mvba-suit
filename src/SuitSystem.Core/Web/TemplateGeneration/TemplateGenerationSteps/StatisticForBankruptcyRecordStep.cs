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
    public class StatisticForBankruptcyRecordStep : IStatisticForBankruptcyRecordStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public StatisticForBankruptcyRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var bankruptcyStatistics = _mediator.Send(new CreateBankruptcyStatistics.Request(templateData, selectedData)).Result;
            if (bankruptcyStatistics.Select(bankruptcyStatistic => _mediator.SaveToSqlServer(bankruptcyStatistic)).Any(result => !result.IsSuccess()))
            {
                return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.WarningFor("failed to save Statistics for Bankruptcy Case " + selectedData.Case.GetCaseNumber())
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