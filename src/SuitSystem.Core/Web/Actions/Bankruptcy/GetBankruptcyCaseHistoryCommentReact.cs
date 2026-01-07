using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseHistoryCommentReact : RequestHandler<GetBankruptcyCaseHistoryCommentReact.Request, ReactResponseModel<BankruptcyHistoryEventReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseHistoryCommentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyHistoryEventReactModel> Get(BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            var item = _mediator.Send(new GetBankruptcyCaseHistoryEventReactModel.Request(bankruptcyCaseEvent)).Result.Single();
            return new ReactResponseModel<BankruptcyHistoryEventReactModel>(item, Alert.Empty());
        }

        protected override ReactResponseModel<BankruptcyHistoryEventReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCaseEvent = _mediator.GetBankruptcyCaseEvent(request.EventId); // checked
            return Get(bankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyHistoryEventReactModel>>
        {
            public Request([NotNull] string eventId)
            {
                EventId = eventId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCaseEvent))]
            public string EventId { get; }
        }
    }
}