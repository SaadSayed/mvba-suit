using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class TryConvertDomainAddressWithCountryToRavenAddressWithCountry : RequestHandler<TryConvertDomainAddressWithCountryToRavenAddressWithCountry.Request, RavenAddressWithCountry>
    {
        [CanBeNull]
        private static RavenAddressWithCountry Convert(AddressWithCountry source)
        {
            if (source is null)
            {
                return null;
            }

            var result = source.MapTo<RavenAddressWithCountry>();
            result.State = source.State;
            result.CountryType = source.CountryType;
            return result;
        }

        protected override RavenAddressWithCountry Handle(Request request)
        {
            return Convert(request.AddressWithCountry);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenAddressWithCountry>
        {
            public Request(AddressWithCountry address)
            {
                AddressWithCountry = address;
            }

            public AddressWithCountry AddressWithCountry { get; }
        }
    }
}