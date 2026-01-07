using System;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetDefendantServiceAddress : RequestHandler<GetDefendantServiceAddress.Request, AddressWithCountry>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDefendantServiceAddress(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public AddressWithCountry Get(Defendant defendant)
        {
            if (defendant.DefendantType != SuitDefendantType.FederalGovernment)
            {
                return defendant.ServiceAddress;
            }

            var attorney = _mediator.Send(new GetUsAttorney.Request(defendant.Case)).Result.ToNonNull();
            var addressWithCountry = attorney.Address.MapTo<AddressWithCountry>();
            if (attorney.Address.Street.IsNullOrEmpty(true) == false)
            {
                addressWithCountry.CountryType = Country.UnitedStates;
            }

            return addressWithCountry;

        }

        protected override AddressWithCountry Handle(Request request)
        {
            return Get(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressWithCountry>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}