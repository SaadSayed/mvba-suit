using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyCaseHistoryCommentReact : RequestHandler<CreateBankruptcyCaseHistoryCommentReact.Request, ReactResponseModel<BankruptcyHistoryEventReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCaseHistoryCommentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyHistoryEventReactModel> CreateComment(string bankruptcyCaseId, string comment)
        {
            var bankruptcyCase = _mediator.GetBankruptcyCase(bankruptcyCaseId); // checked
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                BankruptcyCase = bankruptcyCase,
                CreateDate = _mediator.CurrentDateTime(),
                CreatedBy = _mediator.CurrentUser(),
                Details = comment,
                Event = BankruptcyCaseEventType.Comment,
                EventDate = _mediator.CurrentDateTime()
            };
            var eventAlert = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            if (!eventAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>(null, eventAlert);
            }
            bankruptcyCase.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            var caseAlert = _mediator.SaveToSqlServer(bankruptcyCase);
            if (!caseAlert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>(null, caseAlert);
            }

            var items = _mediator.Send(new GetBankruptcyCaseHistoryEventReactModel.Request(bankruptcyCaseEvent)).Result;
            return new ReactResponseModel<BankruptcyHistoryEventReactModel>(items.Single(), Alert.Success("Comment was saved."));
        }

        protected override ReactResponseModel<BankruptcyHistoryEventReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>(null, alert);
            }

            return CreateComment(request.BankruptcyCaseId, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        [TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyHistoryEventReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull, NotNull]
            public string Comment { get; set; } = "";
        }
    }
}