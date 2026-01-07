using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class RemoveMultipleHoldsFromMultipleAccountsAngular : RequestHandler<RemoveMultipleHoldsFromMultipleAccountsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public RemoveMultipleHoldsFromMultipleAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert RemoveHolds(string holdType, bool applyToAllAccountsForThisOwner, IList<string> enterprisePropertyAccountIds)
        {
            var results = new List<Alert>();
            List<string> holdKeys;
            if (holdType == GetPropertySearchRequestAngularModel.AllHoldKey)
            {
                holdKeys = _mediator.GetAllHolds().Select(x => x.Key).ToList();
            }
            else
            {
                var (hold, holdAlert) = _mediator.TryGetHoldOrAlert(holdType);
                if (hold is null)
                {
                    return holdAlert;
                }
                holdKeys = new List<string> { hold.Key };
            }

            foreach (var accountId in enterprisePropertyAccountIds)
            {
                foreach (var holdKey in holdKeys)
                {
                    var result = _mediator.Send(new RemoveAccountHoldAngular.Request(holdKey, applyToAllAccountsForThisOwner, accountId)).Result;
                    results.Add(result);
                }
            }

            var holdMessage = "All holds were";
            if (holdType != GetPropertySearchRequestAngularModel.AllHoldKey)
            {
                var holdName = _mediator.TryGetHold(holdType)?.Name;
                holdMessage = $"{holdName} was";
            }

            return results.All(x => x.IsSuccess())
                ? Alert.Success($"{holdMessage} successfully removed from the selected accounts")
                : Alert.Failure(results.Where(x => x.IsError()).Select(x => x.Text).ToList().CombineAsEnglishSentence());
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return RemoveHolds(request.HoldType, request.ApplyToAllAccountsForThisOwner, request.EnterprisePropertyAccountIds);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty] // checked in RemoveHolds()
            public string HoldType { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            public bool ApplyToAllAccountsForThisOwner { get; set; }
        }
    }
}