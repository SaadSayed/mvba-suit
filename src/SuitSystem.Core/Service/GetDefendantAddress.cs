using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetDefendantAddress : RequestHandler<GetDefendantAddress.Request, AddressWithCountry>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDefendantAddress(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public AddressWithCountry Get(Defendant defendant, bool useMailingAddress)
        {
            return useMailingAddress
                ? _mediator.Send(new GetDefendantMailingAddressWithFallbackToServiceAddress.Request(defendant)).Result
                : _mediator.Send(new GetDefendantServiceAddress.Request(defendant)).Result;
        }

        protected override AddressWithCountry Handle(Request request)
        {
            return Get(request.Defendant, request.UseMailingAddress);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressWithCountry>
        {
            public Request(Defendant defendant, bool useMailingAddress)
            {
                Defendant = defendant;
                UseMailingAddress = useMailingAddress;
            }

            public Defendant Defendant { get; }
            public bool UseMailingAddress { get; }
        }
    }
}