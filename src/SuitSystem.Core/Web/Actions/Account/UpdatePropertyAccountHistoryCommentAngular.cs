using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class UpdatePropertyAccountHistoryCommentAngular : RequestHandler<UpdatePropertyAccountHistoryCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdatePropertyAccountHistoryCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(string enterprisePropertyAccountId, string description, string eventDate, bool applyToAllAccountsForThisOwner, int hash)
        {

            var alert = _mediator.Send(new DeletePropertyAccountHistoryCommentAngular.Request(enterprisePropertyAccountId, hash)).Result;
            if (!alert.IsSuccess())
            {
                return Alert.Failure($"Error deleting the old comment: {alert.Text}", alert.StatusCode);
            }

            var updateAlert = _mediator.Send(new AddPropertyAccountHistoryCommentAngular.Request
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId,
                ApplyToAllAccountsForThisOwner = applyToAllAccountsForThisOwner,
                Description = description,
                EventDate = eventDate
            }).Result;
            return updateAlert.IsSuccess() ? Alert.Success("Comment was successfully updated.") : updateAlert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            if (request.Description.IsNullOrEmpty(true))
            {
                return Alert.Failure("The comment cannot be blank.");
            }

            return Update(request.EnterprisePropertyAccountId, request.Description, request.EventDate, request.ApplyToAllAccountsForThisOwner, request.Hash);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Description { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string EventDate { get; set; } = "";
            public bool ApplyToAllAccountsForThisOwner { get; set; }
            public int Hash { get; set; }
        }
    }
}