using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseHistoryEventReactModel : RequestHandler<GetBankruptcyCaseHistoryEventReactModel.Request, List<BankruptcyHistoryEventReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseHistoryEventReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<BankruptcyHistoryEventReactModel> Get(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            var createdBy = _mediator.Send(new ResolveUserAlias.Request(bankruptcyCaseEvent.CreatedBy)).Result;
            var eventDescription = _mediator.Send(new BankruptcyCaseEventToEventDescriptionForReact.Request(bankruptcyCaseEvent)).Result;
            var caseEventModel = new BankruptcyHistoryEventReactModel
            {
                BankruptcyCaseId = bankruptcyCaseEvent.BankruptcyCase.Id.ToString(),
                EventDescription = eventDescription.Description,
                EventUrl = new UrlInfo(eventDescription.PageId, eventDescription.ItemId),
                Id = bankruptcyCaseEvent.Id.ToString(),
                EventDate = bankruptcyCaseEvent.EventDate.ToIso8601String(),
                CreateDate = bankruptcyCaseEvent.CreateDate.ToIso8601String(),
                User = new KeyAndDescriptionReactModel(createdBy),
                EventCategory = new KeyAndDescriptionReactModel(bankruptcyCaseEvent.Event)
            };
            if (eventDescription.IsComment)
            {
                caseEventModel.Comment = bankruptcyCaseEvent.Details ?? "";
            }

            var list = new List<BankruptcyHistoryEventReactModel>
            {
                caseEventModel
            };
            return list;

        }

        protected override List<BankruptcyHistoryEventReactModel> Handle(Request request)
        {
            return Get(request.BankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<BankruptcyHistoryEventReactModel>>
        {
            public Request(BankruptcyCaseEvent bankruptcyCaseEvent)
            {
                BankruptcyCaseEvent = bankruptcyCaseEvent;
            }

            public BankruptcyCaseEvent BankruptcyCaseEvent { get; }
        }
    }
}