using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SetupSuitCaseTractModel2 : RequestHandler<SetupSuitCaseTractModel2.Request, SuitCaseTractModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitCaseTractModel2(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override SuitCaseTractModel2 Handle(Request request)
        {
            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            return _mediator.Send(new ConvertToSuitCaseTractModel.Request(request.Case, user)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel2>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}