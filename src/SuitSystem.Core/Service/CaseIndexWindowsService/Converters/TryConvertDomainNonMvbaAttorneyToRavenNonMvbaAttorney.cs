using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class TryConvertDomainNonMvbaAttorneyToRavenNonMvbaAttorney : RequestHandler<TryConvertDomainNonMvbaAttorneyToRavenNonMvbaAttorney.Request, RavenNonMvbaAttorney>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryConvertDomainNonMvbaAttorneyToRavenNonMvbaAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private RavenNonMvbaAttorney Convert(NonMvbaAttorney source)
        {
            if (source is null)
            {
                return null;
            }

            var result = source.MapTo<RavenNonMvbaAttorney>();
            result.Address = _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(source.Address)).Result;
            result.Phone = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Phone)).Result;
            result.Fax = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Fax)).Result;
            return result;
        }

        protected override RavenNonMvbaAttorney Handle(Request request)
        {
            return Convert(request.Attorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenNonMvbaAttorney>
        {
            public Request(NonMvbaAttorney attorney)
            {
                Attorney = attorney;
            }

            public NonMvbaAttorney Attorney { get; }
        }
    }
}