using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class TryConvertDomainAddressToRavenAddress : RequestHandler<TryConvertDomainAddressToRavenAddress.Request, RavenUsAddress>
    {
        [CanBeNull]
        private static RavenUsAddress Convert(Address source)
        {
            if (source is null)
            {
                return null;
            }

            var result = source.MapTo<RavenUsAddress>();
            result.State = source.State;
            return result;
        }

        protected override RavenUsAddress Handle(Request request)
        {
            return Convert(request.Address);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenUsAddress>
        {
            public Request(Address address)
            {
                Address = address;
            }

            public Address Address { get; }
        }
    }
}