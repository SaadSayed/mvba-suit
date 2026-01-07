using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseHistoryEventAngularModel : RequestHandler<GetBankruptcyCaseHistoryEventAngularModel.Request, List<EventListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseHistoryEventAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<EventListItemAngularModel> Get(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            var createdBy = _mediator.Send(new ResolveUserAlias.Request(bankruptcyCaseEvent.CreatedBy)).Result;
            var @event = _mediator.Send(new BankruptcyCaseEventToEventDescriptionForAngular.Request(bankruptcyCaseEvent)).Result;
            var caseEventModel = new EventListItemAngularModel
            {
                EventDescription = @event.Description,
                IsComment = @event.IsComment,
                EventUrl = @event.Url,
                Id = bankruptcyCaseEvent.Id,
                EventDate = bankruptcyCaseEvent.EventDate,
                CreateDate = bankruptcyCaseEvent.CreateDate,
                User = createdBy.DisplayName,
                EventCategory = (bankruptcyCaseEvent.Event.EventCategory == BankruptcyCaseEventCategoryType.Documents 
                    ? EventCategoryType.Documents 
                    : bankruptcyCaseEvent.Event.EventCategory == BankruptcyCaseEventCategoryType.Comments 
                        ? EventCategoryType.Comments
                            : bankruptcyCaseEvent.Event.EventCategory == BankruptcyCaseEventCategoryType.CaseStatus
                            ? EventCategoryType.BankruptcyCaseEvents
                                : EventCategoryType.All).Key,
                RollUp = bankruptcyCaseEvent.Event.RollUp && bankruptcyCaseEvent.LastActionMessage == CaseEventToEventDescriptionModel.Rollup,
                RollUpKey = $"{bankruptcyCaseEvent.Event.Key}_{bankruptcyCaseEvent.Document.Key}",
                Show = true
            };
            if (@event.IsComment)
            {
                caseEventModel.Comment = bankruptcyCaseEvent.Details;
            }

            var list = new List<EventListItemAngularModel>
            {
                caseEventModel
            };
            if (!caseEventModel.RollUp)
            {
                return list;
            }

            list.AddRange(GetRolledUpEvents(bankruptcyCaseEvent));
            return list;
        }

        private IEnumerable<EventListItemAngularModel> GetRolledUpEvents(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            return bankruptcyCaseEvent.BankruptcyCase.BankruptcyCaseHistory
                .Where(x => x.Event == bankruptcyCaseEvent.Event && x.Document == bankruptcyCaseEvent.Document)
                .OrderByDescending(x => x.EventDate)
                .ThenByDescending(x => x.CreateDate)
                .Select(x =>
                {
                    var createdBy = _mediator.Send(new ResolveUserAlias.Request(x.CreatedBy)).Result;
                    var @event = _mediator.Send(new BankruptcyCaseEventToEventDescriptionForAngular.Request(x)).Result;

                    return new EventListItemAngularModel
                    {
                        EventDescription = @event.Description,
                        EventUrl = @event.Url,
                        EventDate = x.EventDate,
                        EventCategory = x.Event.EventCategory.Key,
                        CreateDate = x.CreateDate,
                        User = createdBy.DisplayName,
                        ParentKey = $"{bankruptcyCaseEvent.Event.Key}_{bankruptcyCaseEvent.Document.Key}"
                    };
                })
                .ToList();
        }

        protected override List<EventListItemAngularModel> Handle(Request request)
        {
            return Get(request.BankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EventListItemAngularModel>>
        {
            public Request(BankruptcyCaseEvent bankruptcyCaseEvent)
            {
                BankruptcyCaseEvent = bankruptcyCaseEvent;
            }

            public BankruptcyCaseEvent BankruptcyCaseEvent { get; }
        }
    }
}