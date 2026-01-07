using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Account.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class RemoveReturnDateFromAccountAngular : RequestHandler<RemoveReturnDateFromAccountAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public RemoveReturnDateFromAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Remove(Request request)
        {
            return _mediator.Send(new RemoveReturnDateFromAccount.Request
            {
                EnterprisePropertyAccountId = request.EnterprisePropertyAccountId
            }).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Remove(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}