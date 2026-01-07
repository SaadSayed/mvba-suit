using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupMassMailingStatisticsAngular : RequestHandler<SetupMassMailingStatisticsAngular.Request, MassMailingStatisticsPageModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupMassMailingStatisticsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override MassMailingStatisticsPageModel Handle(Request request)
        {
            var model = new MassMailingStatisticsPageModel
            {
                ReportType = "jurisdiction",
                Counties = new DropDownListModel
                {
                    Values = _mediator.GetAllCounties(x => x.Name)
                        .Where(x => x.CollectableJurisdictions.Any())
                        .Where(x => x.CollectableJurisdictions.SelectMany(t => t.Subjurisdictions).Any(y => y.Active && y.IsClient))
                        .Select(GetCountiesDropDownList.GetItem)
                        .ToList()
                },
                Jurisdictions = new MultiSelectModel
                {
                    Values = new List<KeyValue>(),
                    SelectedValues = new List<KeyValue>()
                },
                Subjurisdictions = new MultiSelectModel(),
                LetterTemplates = new DropDownListModel
                {
                    Values = _mediator.Send(new GetActiveMassMailLetterTemplatesOrderedByDisplayOrderNumber.Request()).Result.ToKeyValue().ToList()
                },
                Requesters = new DropDownListModel
                {
                    Values = new List<KeyValue>()
                },
                Operators = new DropDownListModel
                {
                    Values = new List<KeyValue>()
                },
                Validation = new ValidationModel()
            };
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MassMailingStatisticsPageModel>
        {
        }
    }
}