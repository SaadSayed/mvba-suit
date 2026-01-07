using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeBankruptcyPropertyAccountIsActive : RequestHandler<ChangeBankruptcyPropertyAccountIsActive.Request, Alert>
    {
        private readonly IBankruptcyPropertyAccountEventsUpdateHandler _updateHandler;
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ChangeBankruptcyPropertyAccountIsActive(
            IBankruptcyPropertyAccountEventsUpdateHandler updateHandler,
            IMediator mediator)
        {
            _updateHandler = updateHandler;
            _mediator = mediator;
        }

        private Alert Update(BankruptcyPropertyAccount propertyAccount, bool requestIsActive)
        {
            if (requestIsActive)
            {
                var numberActivePropertyAccountsThatHaveThisEnterpriseId = propertyAccount.BankruptcyTract.BankruptcyCase.ActiveTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts)
                    .Where(x => !x.Inactive)
                    .Count(x => x.Jurisdiction == propertyAccount.Jurisdiction && x.AccountNumber == propertyAccount.AccountNumber);

                if (numberActivePropertyAccountsThatHaveThisEnterpriseId > 0)
                {
                    return Alert.Failure("Cannot Reactivate because the bankruptcy already has a Property Account with this Dataload Account Id.");
                }
            }

            propertyAccount.Inactive = !requestIsActive;

            var result = _mediator.SaveToSqlServer(propertyAccount);
            if (!result.IsSuccess())
            {
                return result;
            }

            return Alert.Success("Bankruptcy PropertyAccount was "+(requestIsActive ? "reactivated" : "deactivated") +".");
        }
        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var propertyAccount = _mediator.GetBankruptcyPropertyAccount(request.Id); // checked
            if (request.IsActive && !propertyAccount.Inactive)
            {
                return Alert.Failure("Bankruptcy Property Account is already active.");
            }

            if (!request.IsActive && propertyAccount.Inactive)
            {
                return Alert.Failure("Bankruptcy Property Account is already inactive.");
            }

            var trackerAction = request.IsActive ? DomainEntityOperation.Reactivate : DomainEntityOperation.Deactivate;
            var snapshot = _updateHandler.BeforeAction(propertyAccount.Id, trackerAction);
            var result = Update(propertyAccount, request.IsActive);
            if (result.IsSuccess())
            {
                _updateHandler.AfterAction(propertyAccount.Id, snapshot, trackerAction);
            }

            return result;
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string Id { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}