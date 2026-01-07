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
    public sealed class ReactivateBankruptcyTractAngular : RequestHandler<ReactivateBankruptcyTractAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ReactivateBankruptcyTractAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Reactivate(BankruptcyTract bankruptcyTract)
        {
            if (!bankruptcyTract.Inactive)
            {
                return Alert.Failure("Bankruptcy Tract has already been reactivated");
            }

            var activeCasePropertyAccountEnterpriseIdLookup = bankruptcyTract.BankruptcyCase.ActiveTracts
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => !x.Inactive)
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(x => x.EnterprisePropertyAccountId)
                .ToHashSet();

            if (bankruptcyTract.BankruptcyPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).Any(activeCasePropertyAccountEnterpriseIdLookup.Contains))
            {
                return Alert.Failure("Cannot Reactivate because the bankruptcy already has a Property Account with a Dataload Account Id from this Tract.");
            }

            bankruptcyTract.Inactive = false;
            var bankruptcyCase = bankruptcyTract.BankruptcyCase;
            var tractsForCase = bankruptcyCase.BankruptcyTracts.ToList();
            tractsForCase.NormalizeDisplayOrderNumbers();
            var notification = _mediator.SaveToSqlServer(bankruptcyTract);
            return notification.BuildAlert<BankruptcyTract>(Operation.Reactivate);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            return Reactivate(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}