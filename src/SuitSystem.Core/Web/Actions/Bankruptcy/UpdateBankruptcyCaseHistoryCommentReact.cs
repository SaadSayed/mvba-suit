using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class UpdateBankruptcyCaseHistoryCommentReact : RequestHandler<UpdateBankruptcyCaseHistoryCommentReact.Request, ReactResponseModel<BankruptcyHistoryEventReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateBankruptcyCaseHistoryCommentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyHistoryEventReactModel> UpdateComment(BankruptcyCaseEvent bankruptcyCaseEvent, string comment)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result)
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>(null, Alert.Failure("You cannot change other users' comments."));
            }
            
            bankruptcyCaseEvent.Details = comment;
            var alert = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            if (!alert.IsSuccess())
            {
                return new ReactResponseModel<BankruptcyHistoryEventReactModel>(null, alert);
            }

            var items = _mediator.Send(new GetBankruptcyCaseHistoryEventReactModel.Request(bankruptcyCaseEvent)).Result;
            return new ReactResponseModel<BankruptcyHistoryEventReactModel>(items.Single(), Alert.Success("Comment was updated."));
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
            return UpdateComment(bankruptcyCaseEvent, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        [TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyHistoryEventReactModel>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCaseEvent))]
            public string EventId { get; set; } = "";
            [TsNotNull, NotNull]
            public string Comment { get; set; } = "";
        }
    }
}