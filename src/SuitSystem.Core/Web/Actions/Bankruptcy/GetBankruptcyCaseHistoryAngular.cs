using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseHistoryAngular : RequestHandler<GetBankruptcyCaseHistoryAngular.Request, EntityHistoryModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseHistoryAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EntityHistoryModel Edit(BankruptcyCase bankruptcyCase)
        {
            var filters = new List<EventCategoryType>
            {
                EventCategoryType.All
            };
            return new EntityHistoryModel
            {
                Details = bankruptcyCase.GetCaseDetails(),
                EntityId = bankruptcyCase.Id,
                Filters = new List<EventCategoryType>
                {
                    EventCategoryType.BankruptcyCaseEvents,
                    EventCategoryType.Documents,
                    EventCategoryType.Comments,
                    EventCategoryType.All
                }
                    .Select(x => new KeyValue(x.Key, x.Description)
                    {
                        Selected = x.Key != EventCategoryType.All.Key
                    })
                    .ToList(),
                Events = RollUpEvents(bankruptcyCase, filters)
                    .SelectMany(x => _mediator.Send(new GetBankruptcyCaseHistoryEventAngularModel.Request(x)).Result)
                    .ToList()
            };
        }

        private static IEnumerable<BankruptcyCaseEvent> RollUpEvents(BankruptcyCase bankruptcyCase, ICollection<EventCategoryType> filters)
        {
            var wantAll = filters.Contains(EventCategoryType.All);
            var wantDocuments = wantAll || filters.Contains(EventCategoryType.Documents);
            var wantComments = wantAll || filters.Contains(EventCategoryType.Comments);
            var wantCaseEvents = wantAll || filters.Contains(EventCategoryType.BankruptcyCaseEvents);

            var documentEvents = wantDocuments ? bankruptcyCase.BankruptcyCaseHistory.Where(x => x.Event.EventCategory == BankruptcyCaseEventCategoryType.Documents).ToList() : new List<BankruptcyCaseEvent>();
            var commentEvents = wantComments ? bankruptcyCase.BankruptcyCaseHistory.Where(x => x.Event.EventCategory == BankruptcyCaseEventCategoryType.Comments).ToList() : new List<BankruptcyCaseEvent>();
            var caseEvents = wantCaseEvents ? bankruptcyCase.BankruptcyCaseHistory.Where(x => x.Event.EventCategory == BankruptcyCaseEventCategoryType.CaseStatus).ToList() : new List<BankruptcyCaseEvent>();

            var bankruptcyCaseEvents = wantAll 
                ? bankruptcyCase.BankruptcyCaseHistory
                : documentEvents.Concat(commentEvents).Concat(caseEvents).ToList();
            if (wantAll || wantDocuments)
            {
                var rolledUp = bankruptcyCaseEvents
                    .Where(x => x.Event.RollUp)
                    .GroupBy(x => x.Document)
                    .Select(x =>
                    {
                        if (x.Count() == 1)
                        {
                            return x.First();
                        }

                        var last = x.OrderByDescending(y => y.EventDate).ThenByDescending(y => y.CreateDate).First();
                        return new BankruptcyCaseEvent
                        {
                            Event = last.Event,
                            Document = x.Key,
                            EventDate = last.EventDate,
                            BankruptcyCase = last.BankruptcyCase,
                            CreateDate = last.CreateDate,
                            CreatedBy = last.CreatedBy,
                            LastActionMessage = CaseEventToEventDescriptionModel.Rollup
                        };
                    });
                bankruptcyCaseEvents = bankruptcyCaseEvents
                    .Where(x => !x.Event.RollUp)
                    .Concat(rolledUp)
                    .ToList();
            }

            return bankruptcyCaseEvents
                .OrderByDescending(x => x.EventDate)
                .ThenByDescending(x => x.CreateDate)
                .ToList();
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
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Edit(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityHistoryModel>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}