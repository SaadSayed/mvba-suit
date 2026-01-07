using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SettingEventRecordStep : ISettingEventRecordStep
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingEventRecordStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public DocumentGenerationStepResult Execute(TemplateData templateData, SelectedData selectedData)
        {
            var setting = selectedData.Case.SettingCases.FirstOrDefault(x => !x.Withdrawn)?.Setting;
            if (setting is null)
            {
                return new DocumentGenerationStepResult
                {
                    Case = selectedData.Case,
                    DocumentType = selectedData.DocumentType,
                    Result = Notification.Empty
                };
            }

            var settingEvent = _mediator.Send(new ConvertToSettingEvent.Request(templateData.CreatedBy, templateData.CreateDate, setting, selectedData.DocumentType, selectedData.Case.GetCaseNumber(), selectedData.Case.Id)).Result;
            var result = _mediator.SaveToSqlServer(settingEvent);
            if (!result.IsSuccess())
            {
                aeridyAndDeveloperLogger.Warn("Failed to record case event for Setting: " + setting.SearchName);
            }

            setting.SettingHistory.Add(settingEvent);

            return new DocumentGenerationStepResult
            {
                Case = selectedData.Case,
                DocumentType = selectedData.DocumentType,
                Result = result.IsSuccess() ? Notification.Empty : Notification.WarningFor("Failed to record case event for Setting " + setting.SearchName)
            };
        }
    }
}