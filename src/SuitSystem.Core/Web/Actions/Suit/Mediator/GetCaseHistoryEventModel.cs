using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseHistoryEventModel : RequestHandler<GetCaseHistoryEventModel.Request, List<EventListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseHistoryEventModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<EventListItemAngularModel> Get(CaseEvent caseEvent)
        {
            var createdBy = _mediator.Send(new ResolveUserAlias.Request(caseEvent.CreatedBy)).Result;
            var @event = _mediator.Send(new CaseEventToEventDescriptionModel.Request(caseEvent)).Result;
            if (@event is null)
            {
                return new List<EventListItemAngularModel>();  
            }
            var @case = caseEvent.Case;
            var caseEventModel = new EventListItemAngularModel
            {
                CaseId = @case.Id,
                CaseNumber = @case.GetCaseNumber(),
                EventDescription = @event.Description,
                IsComment = @event.IsComment,
                EventUrl = @event.Url,
                Id = caseEvent.Id,
                EventDate = caseEvent.EventDate,
                CreateDate = caseEvent.CreateDate,
                User = createdBy.DisplayName,
                EventCategory = caseEvent.Event.EventCategory.Key,
                RollUp = caseEvent.Event.RollUp && caseEvent.LastActionMessage == CaseEventToEventDescriptionModel.Rollup,
                RollUpKey = $"{caseEvent.Event.Key}_{caseEvent.Document.Key}",
                Show = true
            };
            if (@event.IsComment)
            {
                caseEventModel.Comment = caseEvent.Details;
            }

            var list = new List<EventListItemAngularModel>
            {
                caseEventModel
            };
            if (!caseEventModel.RollUp)
            {
                return list;
            }

            list.AddRange(GetRolledUpEvents(caseEvent));
            return list;
        }

        public IEnumerable<EventListItemAngularModel> GetRolledUpEvents(CaseEvent caseEvent)
        {
            return caseEvent.Case.CaseHistory
                .Where(x => x.Event == caseEvent.Event && x.Document == caseEvent.Document)
                .OrderByDescending(x => x.CreateDate)
                .ThenByDescending(x => x.EventDate)
                .Select(x =>
                {
                    var createdBy = _mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result;
                    var @event = _mediator.Send(new CaseEventToEventDescriptionModel.Request(x)).Result;
                    if (@event is null)
                    {
                        return null; // i.e. Tract added to Sale then later removed from that sale, we don't have a link to know which tract it was
                    }

                    return new EventListItemAngularModel
                    {
                        EventDescription = @event.Description,
                        EventUrl = @event.Url,
                        EventDate = x.EventDate,
                        EventCategory = x.Event.EventCategory.Key,
                        CreateDate = x.CreateDate,
                        User = createdBy.DisplayName,
                        ParentKey = $"{caseEvent.Event.Key}_{caseEvent.Document.Key}"
                    };
                })
                .Where(x=>null != x)
                .ToList();
        }

        protected override List<EventListItemAngularModel> Handle(Request request)
        {
            return Get(request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EventListItemAngularModel>>
        {
            public Request(CaseEvent caseEvent)
            {
                CaseEvent = caseEvent;
            }

            public CaseEvent CaseEvent { get; }
        }
    }
}