using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeactivateTractPropertyAccountAngular : RequestHandler<DeactivateTractPropertyAccountAngular.Request, Alert>
    {
        private const string TractPropertyAccountCannotBeDeactivatedAsItIsInSaleErrorMessage = "Tract Property Account cannot be deactivated as it is in the following sale(s): {0}";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeactivateTractPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Deactivate(TractPropertyAccount tractPropertyAccount)
        {
            if (tractPropertyAccount.Inactive)
            {
                return Alert.Failure("Tract Property Account has already been deactivated");
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
            {
                return Alert.Failure("User is not a valid user in " + Core.Constants.SystemName);
            }

            if (tractPropertyAccount.Tract.SaleTracts.Any(x => x.Status == TractSaleStatus.SalePending))
            {
                var message = string.Format(TractPropertyAccountCannotBeDeactivatedAsItIsInSaleErrorMessage, _mediator.Send(new GetSaleNames.Request(tractPropertyAccount.Tract.SaleTracts)).Result);
                return Alert.Failure(message);
            }

            tractPropertyAccount.Inactive = true;

            var currentDate = _mediator.CurrentDateTime();
            var @case = tractPropertyAccount.Tract.Case;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractPropertyAccountDeactivatedInCase,
                LastActionMessage = $"Property Account {tractPropertyAccount.AccountNumber} deactivated in Case {@case.GetCaseNumber()}",
                Document = DocumentType.None,
                Details = tractPropertyAccount.AccountNumber,
                ReferenceId = tractPropertyAccount.Id,
                Case = @case
            };
            var result = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;
            if (result.Item1 && !(tractPropertyAccount.EnterprisePropertyAccountId is null))
            {
                var suitLastAction = _mediator.Send(new GetSuitLastActionForTractPropertyAccountEvent.Request(tractPropertyAccount, caseEvent)).Result;
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName,
                    new List<SuitLastAction>
                    {
                        suitLastAction
                    })).Wait();
            }

            var notification = _mediator.SaveToSqlServer(tractPropertyAccount);
            return notification.BuildAlert<TractPropertyAccount>(Operation.Deactivate);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.Id); // checked

            return Deactivate(tractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}