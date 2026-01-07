using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class AddHoldToMultipleAccountsAngular : RequestHandler<AddHoldToMultipleAccountsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public AddHoldToMultipleAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert SaveHolds(string holdKey, string holdDateStr, IList<string> enterprisePropertyAccountIds, bool applyToAllAccountsForThisOwner)
        {
            var hold = _mediator.GetHold(holdKey); // checked

            var (holdDate, holdDateAlert) = holdDateStr.TryGetDateOrAlert("Hold Date");
            if (holdDate is null)
            {
                return holdDateAlert;
            }

            var results = new List<Alert>();
            foreach (var accountId in enterprisePropertyAccountIds)
            {
                var result = _mediator.Send(new CreateAccountHold.Request(holdKey, holdDate, accountId, applyToAllAccountsForThisOwner)).Result;
                results.Add(result);
            }

            return results.All(x => x.IsSuccess())
                ? Alert.Success($"{hold.Name} was successfully applied for the selected accounts")
                : Alert.Failure(results.Where(x => x.IsError()).Select(x => x.Text).ToList().CombineAsEnglishSentence());
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return SaveHolds(request.HoldKey, request.HoldDate, request.EnterprisePropertyAccountIds, request.ApplyToAllAccountsForThisOwner);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request()
            {
                // exists so json can map to this object when the controller action is called
            }

            public Request(string holdKey, string holdDate, IList<string> enterprisePropertyAccountIds, bool applyToAllAccountsForThisOwner)
            {
                HoldKey = holdKey;
                HoldDate = holdDate;
                EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
                ApplyToAllAccountsForThisOwner = applyToAllAccountsForThisOwner;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
            public string HoldKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string HoldDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            public bool ApplyToAllAccountsForThisOwner { get; set; }
        }
    }
}