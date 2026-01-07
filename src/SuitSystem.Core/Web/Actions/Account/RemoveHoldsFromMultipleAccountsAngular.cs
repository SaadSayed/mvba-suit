using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class RemoveHoldsFromMultipleAccountsAngular : RequestHandler<RemoveHoldsFromMultipleAccountsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveHoldsFromMultipleAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert SaveHolds(Request request)
        {
            var results = new List<Alert>();
            foreach (var keyValue in request.AccountHolds)
            {
                var enterprisePropertyAccountId = keyValue.EnterprisePropertyAccountId;
                var holdKey = keyValue.HoldKey;
                var result = _mediator.Send(new RemoveAccountHoldAngular.Request(holdKey, false, enterprisePropertyAccountId)).Result;
                results.Add(result);
            }

            var successfulCount = results.Count(x => x.IsSuccess());
            return Alert.Success(successfulCount + " holds were successfully removed.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            foreach (var keyValue in request.AccountHolds)
            {
                if (!keyValue.IsValidRequestComponent(out var validationAlert))
                {
                    return validationAlert;
                }
            }

            return SaveHolds(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<AccountIdToHoldKey> AccountHolds { get; set; } = new List<AccountIdToHoldKey>();
        }
    }
}