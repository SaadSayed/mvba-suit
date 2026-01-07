using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Converters;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenReferenceFirmLocation : RequestHandler<PopulateRavenReferenceFirmLocation.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateRavenReferenceFirmLocation(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Convert(IHavePopulateReferenceFirmLocationFields source, RavenReferenceFirmLocation location)
        {
            if (!source.IsValidRavenObject<RavenLetterTemplate>(out var alert))
            {
                return alert;
            }

            if (string.IsNullOrEmpty(source.Address.Street) || string.IsNullOrEmpty(source.Address.City) || string.IsNullOrEmpty(source.Address.StateKey))
            {
                return Alert.Failure("Address is required.");
            }

            location.LocationName = source.LocationName;
            location.Inactive = source.Inactive;
            location.MainPhoneNumber = _mediator.Send(new ConvertToRavenPhone.Request(source.Phone)).Result;
            location.FaxNumber = _mediator.Send(new ConvertToRavenPhone.Request(source.Fax)).Result;
            location.Address = ConvertAddress(source);

            return Alert.Empty();
        }

        private RavenUsAddress ConvertAddress(IHavePopulateReferenceFirmLocationFields request)
        {
            var result = _mediator.Send(new ConvertToAddress.Request(request.Address)).Result;
            return _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(result)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Source, request.Location);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateReferenceFirmLocationFields source, RavenReferenceFirmLocation location)
            {
                Source = source;
                Location = location;
            }

            public IHavePopulateReferenceFirmLocationFields Source { get; }
            public RavenReferenceFirmLocation Location { get; }
        }
    }
}