using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetAdLitemAttorney : RequestHandler<GetAdLitemAttorney.Request, NonMvbaAttorney>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAdLitemAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private NonMvbaAttorney Get(Case @case)
        {
            return _mediator.Send(new GetAdLitemAttorneys.Request(@case)).Result.FirstOrDefault(x => !string.IsNullOrEmpty(x.BarNumber));
        }

        protected override NonMvbaAttorney Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<NonMvbaAttorney>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}