using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SettingEventRecordForSetListStep : ISettingEventRecordForSetListStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SettingEventRecordForSetListStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(DocumentType documentType, TemplateData templateData, Setting setting, IEnumerable<Case> cases)
        {
            var settingEvent = _mediator.Send(new ConvertToSettingEvent.Request(templateData.CreatedBy, templateData.CreateDate, setting, DocumentType.SetList)).Result;
            var result = _mediator.SaveToSqlServer(settingEvent);
            return result.IsSuccess() ? Notification.Empty : Notification.WarningFor("Failed to record case event for Setting: {0}", setting.SearchName);
        }
    }
}