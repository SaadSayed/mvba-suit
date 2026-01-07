using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class AddPropertyAccountHistoryCommentAngular : RequestHandler<AddPropertyAccountHistoryCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddPropertyAccountHistoryCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Create(EnterprisePropertyAccount enterprisePropertyAccount, string description, DateTime? eventDate, bool applyToAllAccountsForThisOwner)
        {
            var comment = new PropertyAccountHistory
            {
                CreateDate = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Description = description,
                EventDate = eventDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                TypeCode = PropertyAccountHistoryType.Comment.Description,
                User = _mediator.CurrentUser().Key
            };

            var addCommentsToMultipleAccountsRequest = new AddCommentToMultipleAccountsAsync.Request(
                enterprisePropertyAccount.JurisdictionKey,
                enterprisePropertyAccount.AccountNumber,
                comment,
                applyToAllAccountsForThisOwner,
                _mediator.CurrentUser().LoginName);
            if (!applyToAllAccountsForThisOwner)
            {
                return _mediator.Send(addCommentsToMultipleAccountsRequest).Result.ToAlert("Comment was successfully added");
            }

            _mediator.SendAsync(addCommentsToMultipleAccountsRequest);
            return Alert.Success("Your comments will be added within a few moments depending on the number of accounts affected.");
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

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            // ReSharper disable once AssignNullToNotNullAttribute
            var eventDate = request.EventDate.TryGetDate(); // checked in IsValidRequest
            return Create(enterprisePropertyAccount, request.Description, eventDate, request.ApplyToAllAccountsForThisOwner);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Description { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
            public string EventDate { get; set; }
            public bool ApplyToAllAccountsForThisOwner { get; set; }
        }
    }
}