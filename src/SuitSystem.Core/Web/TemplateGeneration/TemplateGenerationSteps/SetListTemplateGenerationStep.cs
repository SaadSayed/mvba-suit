using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.TemplateGeneration.TemplateGenerationSteps
{
    [UsedImplicitly]
    public class SetListTemplateGenerationStep : ISetListTemplateGenerationStep
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetListTemplateGenerationStep(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Notification Execute(DocumentType documentType, TemplateData templateData, Setting setting, IEnumerable<Case> cases)
        {
            // this guard can be removed when the following returns 0: select COUNT(*) from Judgment where Court_id is null
            if ((setting.SettingLocationType == SettingLocationType.IndividualCourt && setting.Court is null) ||
                (setting.SettingLocationType == SettingLocationType.SettingLocation && string.IsNullOrEmpty(setting.OtherLocation)))
            {
                return Notification.ErrorFor("Please set the Court for this " + DomainEntityUIDescription.GetFor(typeof(Setting)));
            }

            var setListTemplateData = _mediator.Send(new ConvertToSetListTemplateData.Request(setting, cases, templateData.IncludeAccountNumbers, documentType)).Result;
            return _mediator.Send(new GenerateAndSaveSuitTemplate.Request(templateData, documentType, new Case(), setListTemplateData)).Result;
        }
    }
}