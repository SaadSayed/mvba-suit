using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class MarkAccountReturnedByIdAngular : RequestHandler<MarkAccountReturnedByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkAccountReturnedByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert MarkReturned(string returnDateStr, string enterprisePropertyAccountId)
        {
            var (returnDate,returnDateAlert) = returnDateStr.TryGetDateOrAlert("Return Date");
            if (returnDate is null)
            {
                return returnDateAlert;
            }

            var oneOffAccount = _mediator.Send(new GetOneOffEnterprisePropertyAccount.Request(enterprisePropertyAccountId)).Result;
            Alert oneOffResult = null;
            if (!(oneOffAccount is null))
            {
                oneOffResult = _mediator.Send(new MarkAccountReturned.Request(returnDate.Value, oneOffAccount)).Result;
            }

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId);
            if (enterprisePropertyAccount is null)
            {
                if (!(oneOffResult is null))
                {
                    return oneOffResult;
                }
                return Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(enterprisePropertyAccountId);
            }
            var alert = _mediator.Send(new MarkAccountReturned.Request(returnDate.Value, enterprisePropertyAccount)).Result;

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return MarkReturned(request.ReturnDate, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string ReturnDate { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}