using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertMessageAddressToDomainAddress : RequestHandler<ConvertMessageAddressToDomainAddress.Request, Address>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertMessageAddressToDomainAddress(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Address Convert(Common.Messaging.SuitSystem.Messages.Address source)
        {
            var address = source.MapTo<Address>();
            if (!(source is null))
            {
                address.State = _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(Country.UnitedStates)
                    .SingleOrDefault(x => x.StateCode.Equals(source.State, StringComparison.InvariantCultureIgnoreCase));
            }

            return address;
        }

        protected override Address Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Address>
        {
            public Request(Common.Messaging.SuitSystem.Messages.Address source)
            {
                Source = source;
            }

            public Common.Messaging.SuitSystem.Messages.Address Source { get; }
        }
    }
}