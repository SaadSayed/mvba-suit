using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetCaseHistoryAngular : RequestHandler<GetCaseHistoryAngular.Request, EntityHistoryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseHistoryAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityHistoryModel Edit(Case @case)
        {
            var filters = new List<EventCategoryType>
            {
                EventCategoryType.All
            };
            var model = new EntityHistoryModel
            {
                Details = @case.GetCaseDetails(),
                EntityId = @case.Id,
                Filters = new List<EventCategoryType>
                    {
                        EventCategoryType.CaseEvents,
                        EventCategoryType.Documents,
                        EventCategoryType.Comments,
                        EventCategoryType.All
                    }
                    .Select(x => new KeyValue(x.Key, x.Description)
                    {
                        Selected = x.Key != EventCategoryType.All.Key
                    })
                    .ToList(),
                Events = RollUpEvents(@case, filters)
                    .SelectMany(x => _mediator.Send(new GetCaseHistoryEventModel.Request(x)).Result)
                    .ToList()
            };
            return model;
        }

        private static IEnumerable<CaseEvent> RollUpEvents(Case @case, ICollection<EventCategoryType> filters)
        {
            var caseEvents = filters.Contains(EventCategoryType.All) ? @case.CaseHistory : @case.CaseHistory.Where(caseEvent => filters.Contains(caseEvent.Event.EventCategory)).ToList();
            if (filters.Contains(EventCategoryType.Documents) || filters.Contains(EventCategoryType.All))
            {
                var rolledUpEvents = caseEvents
                    .Where(x => x.Event.RollUp)
                    .GroupBy(x => $"{x.Event.Key}_{x.Document.Key}")
                    .Select(x =>
                    {
                        if (x.Count() == 1)
                        {
                            return x.First();
                        }

                        var caseEventType = x.First().Event;
                        var last = x.OrderByDescending(y => y.CreateDate).ThenByDescending(y => y.EventDate).ThenByDescending(y => y.Event.DisplayOrderNumber).First();
                        return new CaseEvent
                        {
                            Event = caseEventType,
                            Document = last.Document,
                            EventDate = last.EventDate,
                            Case = last.Case,
                            CreateDate = last.CreateDate,
                            CreatedBy = last.CreatedBy,
                            LastActionMessage = CaseEventToEventDescriptionModel.Rollup
                        };
                    });
                caseEvents = caseEvents
                    .Where(x => !x.Event.RollUp)
                    .Concat(rolledUpEvents)
                    .OrderByDescending(x => x.CreateDate)
                    .ThenByDescending(x => x.EventDate)
                    .ToList();
            }

            return caseEvents;
        }

        protected override EntityHistoryModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EntityHistoryModel
                {
                    Alert = alert
                };
            }

            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            return Edit(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityHistoryModel>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}