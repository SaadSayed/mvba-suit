using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetDefendantMailingAddressWithFallbackToServiceAddress : RequestHandler<GetDefendantMailingAddressWithFallbackToServiceAddress.Request, AddressWithCountry>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDefendantMailingAddressWithFallbackToServiceAddress(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static bool HasMailingAddress(AddressWithCountry address)
        {
            if (address?.CountryType?.CountryCode is null)
            {
                return false;
            }

            if (address.CountryType.CountryCode == Country.Unknown.CountryCode)
            {
                return false;
            }

            return !string.IsNullOrEmpty(address.Street);
        }

        public static bool HasMailingAddress(Address address)
        {
            return !string.IsNullOrEmpty(address.Street);
        }

        private AddressWithCountry Get(Defendant defendant)
        {
            return HasMailingAddress(defendant.MailingAddress)
                ? defendant.MailingAddress
                : _mediator.Send(new GetDefendantServiceAddress.Request(defendant)).Result;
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