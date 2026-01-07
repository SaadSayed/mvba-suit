using System.Diagnostics;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class CaseEventRecordStep : ICaseEventRecordStep
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public CaseEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var notification = new Notification();

            foreach (var caseEventType in selectedData.DocumentType.CaseEventTypes)
            {
                var caseEvent = _mediator.Send(new ConvertToSuitCaseCaseEvent.Request(templateData.CreatedBy, templateData.EventDate ?? templateData.CreateDate, templateData.CreateDate, selectedData.Case, caseEventType, selectedData.DocumentType)).Result;
                var result = _mediator.Send(new AddEventToCaseHistory.Request(selectedData.Case, caseEvent)).Result;
                if (!result.Item2.IsValid)
                {
                    notification.Add(Notification.WarningFor("Failed to record {0}", caseEventType.Description));
                    aeridyAndDeveloperLogger.Warn("failed to record " + caseEventType.Description);
                }
            }

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = notification
            };
        }
    }
}