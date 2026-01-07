using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAddressLabelAction : RequestHandler<ConvertToAddressLabelAction.Request, AddressLabel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAddressLabelAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddressLabel Convert(Address source, [CanBeNull] string name, [CanBeNull] string company)
        {
            var addressLabel = CreateAddressLabel(name, company);
            addressLabel.Address = _mediator.ToContactDetails(source);
            return addressLabel;
        }

        private AddressLabel Convert(AddressWithCountry source, [CanBeNull] string name, [CanBeNull] string company)
        {
            var addressLabel = CreateAddressLabel(name, company);
            addressLabel.Address = _mediator.Send(new ConvertToContactDetails.Request(source)).Result;
            return addressLabel;
        }

        private AddressLabel Convert(AddressWithCountryAndCounty source, [CanBeNull] string name, [CanBeNull] string company)
        {
            var addressLabel = CreateAddressLabel(name, company);
            addressLabel.Address = _mediator.Send(new ConvertToContactDetails.Request(source)).Result;
            return addressLabel;
        }

        private AddressLabel Convert(RavenUsAddress source, [CanBeNull] string name, [CanBeNull] string company)
        {
            var addressLabel = CreateAddressLabel(name, company);
            addressLabel.Address = _mediator.Send(new ConvertToContactDetails.Request(source)).Result;
            return addressLabel;
        }

        private AddressLabel Convert(RavenAddressWithCountryAndCounty source, [CanBeNull]  string name, [CanBeNull]  string company)
        {
            var addressLabel = CreateAddressLabel(name, company);
            addressLabel.Address = _mediator.Send(new ConvertToContactDetails.Request(source)).Result;
            return addressLabel;
        }

        private static AddressLabel CreateAddressLabel([CanBeNull] string name, [CanBeNull]  string company)
        {
            var addressLabel = new AddressLabel
            {
                Company = company,
                HasCompany = !string.IsNullOrEmpty(company),
                HasName = !string.IsNullOrEmpty(name),
                Name = name
            };
            return addressLabel;
        }

        protected override AddressLabel Handle(Request request)
        {
            if (!(request.Address is null))
            {
                return Convert(request.Address, request.Name, request.Company);
            }

            if (!(request.AddressWithCountry is null))
            {
                return Convert(request.AddressWithCountry, request.Name, request.Company);
            }

            if (!(request.AddressWithCountryAndCounty is null))
            {
                return Convert(request.AddressWithCountryAndCounty, request.Name, request.Company);
            }

            if (!(request.RavenUsAddress is null))
            {
                return Convert(request.RavenUsAddress, request.Name, request.Company);
            }

            if (!(request.RavenAddressWithCountryAndCounty is null))
            {
                return Convert(request.RavenAddressWithCountryAndCounty, request.Name, request.Company);
            }

            // assume whatever address we received is null
            return Convert(request.RavenAddressWithCountryAndCounty, request.Name, request.Company);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressLabel>
        {
            public Request([NotNull] Address address, [CanBeNull] string name, [CanBeNull] string company = null)
            {
                Address = address;
                Name = name;
                Company = company;
            }

            public Request([NotNull] AddressWithCountry addressWithCountry, [CanBeNull] string name, [CanBeNull] string company = null)
            {
                AddressWithCountry = addressWithCountry;
                Name = name;
                Company = company;
            }

            public Request([NotNull] AddressWithCountryAndCounty addressWithCountryAndCounty, [CanBeNull] string name, [CanBeNull] string company = null)
            {
                AddressWithCountryAndCounty = addressWithCountryAndCounty;
                Name = name;
                Company = company;
            }

            public Request([NotNull] RavenUsAddress ravenUsAddress, [CanBeNull] string name, [CanBeNull] string company = null)
            {
                RavenUsAddress = ravenUsAddress;
                Name = name;
                Company = company;
            }

            public Request([NotNull] RavenAddressWithCountryAndCounty addressWithCountryAndCounty, [CanBeNull] string name, [CanBeNull] string company = null)
            {
                RavenAddressWithCountryAndCounty = addressWithCountryAndCounty;
                Name = name;
                Company = company;
            }

            [CanBeNull]
            public RavenUsAddress RavenUsAddress { get; }
            [CanBeNull]
            public RavenAddressWithCountryAndCounty RavenAddressWithCountryAndCounty { get; }
            [CanBeNull]
            public AddressWithCountryAndCounty AddressWithCountryAndCounty { get; }
            [CanBeNull]
            public AddressWithCountry AddressWithCountry { get; }
            [CanBeNull]
            public Address Address { get; }
            [CanBeNull]
            public string Name { get; }
            [CanBeNull]
            public string Company { get; }
        }
    }
}