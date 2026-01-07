using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ReactivateBankruptcyPropertyAccountAngular : RequestHandler<ReactivateBankruptcyPropertyAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateBankruptcyPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(string bankruptcyPropertyAccountId)
        {
            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(bankruptcyPropertyAccountId); // checked

            var numberActivePropertyAccountsThatHaveThisEnterpriseId = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.ActiveTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => !x.Inactive)
                .Count(x => x.Jurisdiction == bankruptcyPropertyAccount.Jurisdiction && x.AccountNumber == bankruptcyPropertyAccount.AccountNumber);

            if (numberActivePropertyAccountsThatHaveThisEnterpriseId > 0)
            {
                return Alert.Failure("Cannot Reactivate because the suit already has a Property Account with this Dataload Account Id.");
            }

            var alert = Reactivate(bankruptcyPropertyAccount);
            return alert.BuildAlert<BankruptcyPropertyAccount>(Operation.Reactivate);
        }

        private Alert Reactivate(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (!bankruptcyPropertyAccount.Inactive)
            {
                return Alert.Failure("Bankruptcy Property Account has already been reactivated");
            }

            var user = _mediator.CurrentUser();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (user is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return Alert.Failure("User is not a valid user in " + Core.Constants.SystemName);
            }
            // ReSharper restore HeuristicUnreachableCode

            bankruptcyPropertyAccount.Inactive = false;
            return _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Reactivate(request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}