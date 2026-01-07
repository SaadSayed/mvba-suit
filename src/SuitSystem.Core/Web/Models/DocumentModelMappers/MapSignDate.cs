using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Web.Models.DocumentModelMappers
{
    [UsedImplicitly]
    public sealed class MapSignDate : NotificationHandler<MapTemplateDataAndTemplateAggregateListRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MapSignDate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Map(dynamic source, TemplateData templateData)
        {
            DateTime? signDate = source.SignDate;
            if (signDate.HasValue)
            {
                templateData.SignDay = signDate.Value.Day;
                templateData.SignMonth = _mediator.Send(new GetMonth.Request(signDate.Value.Month)).Result.MonthName;
                templateData.SignYear = signDate.Value.Year;
            }
        }

        private static bool IsMatch(TemplateData templateData)
        {
            return templateData.AnyRequestedDocumentTypeNeeds<INeedSignDate>();
        }

        protected override void Handle(MapTemplateDataAndTemplateAggregateListRequest notification)
        {
            if (!IsMatch(notification.TemplateData))
            {
                return;
            }

            Map(notification.Source, notification.TemplateData);
        }
    }
}