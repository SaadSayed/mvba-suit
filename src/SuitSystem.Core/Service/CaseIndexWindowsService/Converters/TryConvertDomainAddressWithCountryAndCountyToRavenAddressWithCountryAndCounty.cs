using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class TryConvertDomainAddressWithCountryAndCountyToRavenAddressWithCountryAndCounty : RequestHandler<TryConvertDomainAddressWithCountryAndCountyToRavenAddressWithCountryAndCounty.Request, RavenAddressWithCountryAndCounty>
    {
        // ReSharper disable once SuggestBaseTypeForParameter
        [CanBeNull]
        private static RavenAddressWithCountryAndCounty Convert(AddressWithCountryAndCounty source)
        {
            if (source is null)
            {
                return null;
            }

            var result = source.MapTo<RavenAddressWithCountryAndCounty>();
            result.State = source.State;
            result.CountryType = source.CountryType;
            return result;
        }

        protected override RavenAddressWithCountryAndCounty Handle(Request request)
        {
            return Convert(request.AddressWithCountryAndCounty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenAddressWithCountryAndCounty>
        {
            public Request(AddressWithCountryAndCounty address)
            {
                AddressWithCountryAndCounty = address;
            }

            public AddressWithCountryAndCounty AddressWithCountryAndCounty { get; }
        }
    }
}