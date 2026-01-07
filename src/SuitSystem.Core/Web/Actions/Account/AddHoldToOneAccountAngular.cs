using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class AddHoldToOneAccountAngular : RequestHandler<AddHoldToOneAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public AddHoldToOneAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert SaveHold(string holdKey, string holdDateStr, string enterprisePropertyAccountId, bool applyToAllAccountsForThisOwner)
        {
            var (holdDate, holdDateAlert) = holdDateStr.TryGetDateOrAlert("Hold Date");
            if (holdDate is null)
            {
                return holdDateAlert;
            }

            var result = _mediator.Send(new CreateAccountHold.Request(holdKey, holdDate, enterprisePropertyAccountId, applyToAllAccountsForThisOwner)).Result;

            return result.IsSuccess() ? Alert.Success("Hold was successfully applied to the selected account.") : result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return SaveHold(request.HoldKey, request.HoldDate, request.EnterprisePropertyAccountId, request.ApplyToAllAccountsForThisOwner);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
            public string HoldKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string HoldDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            public bool ApplyToAllAccountsForThisOwner { get; set; }
        }
    }
}