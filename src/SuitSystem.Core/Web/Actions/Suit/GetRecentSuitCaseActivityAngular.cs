using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetRecentSuitCaseActivityAngular : RequestHandler<GetRecentSuitCaseActivityAngular.Request, EntityHistoryModel>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRecentSuitCaseActivityAngular(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private static CaseEvent ConvertToCaseEvent(Record record)
        {
            var caseEvent = new CaseEvent
            {
                Case = new Case
                {
                    Id = int.Parse(record.GetField<string>("Case_id")),
                    CauseNumber = record.GetField<string>(nameof(Case.CauseNumber)),
                    ControlNumber = record.GetField<string>(nameof(Case.ControlNumber))
                },
                Id = int.Parse(record.GetField<string>(nameof(CaseEvent.Id))),
                Event = SuitCaseEventType.GetFor(record.GetField<string>(nameof(CaseEvent.Event))),
                Document = DocumentType.GetFor(record.GetField<string>(nameof(CaseEvent.Document))),
                CreateDate = record.GetField<string>(nameof(CaseEvent.CreateDate)).GetDate(),
                EventDate = record.GetField<string>(nameof(CaseEvent.EventDate)).GetDate(),
                Details = record.GetField<string>(nameof(CaseEvent.Details)),
                CreatedBy = new User
                {
                    Alias = record.GetField<string>(nameof(User.Alias)) == "" ? null : record.GetField<string>(nameof(User.Alias)),
                    LoginName = record.GetField<string>(nameof(User.LoginName)),
                    FirstName = record.GetField<string>(nameof(User.FirstName)),
                    MiddleName = record.GetField<string>(nameof(User.MiddleName)),
                    LastName = record.GetField<string>(nameof(User.LastName))
                }
            };
            {
                if (int.TryParse(record.GetField<string>(nameof(CaseEvent.ReferenceId)), out var result))
                {
                    caseEvent.ReferenceId = result;
                }
            }
            return caseEvent;
        }

        protected override EntityHistoryModel Handle(Request request)
        {
            var events = _repository.ExecuteRawSqlQuery(new RecentSuitActivityRawSqlQuery()).Select(ConvertToCaseEvent);

            return new EntityHistoryModel
            {
                Events = events.SelectMany(x => _mediator.Send(new GetCaseHistoryEventModel.Request(x)).Result).ToList()
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EntityHistoryModel>
        {
        }
    }
}