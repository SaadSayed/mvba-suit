using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SetupBankruptcyCaseTractModel2 : RequestHandler<SetupBankruptcyCaseTractModel2.Request, BankruptcyCaseTractModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBankruptcyCaseTractModel2(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override BankruptcyCaseTractModel2 Handle(Request request)
        {
            var @case = _mediator.GetBankruptcyCase(request.BankruptcyCaseId);
            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            return _mediator.Send(new ConvertToBankruptcyCaseTractModel2.Request(@case, user)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseTractModel2>
        {
            public Request(int bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public int BankruptcyCaseId { get; }
        }
    }
}