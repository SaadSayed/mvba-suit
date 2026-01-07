using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAddressWithCountryAndCounty : RequestHandler<ConvertToAddressWithCountryAndCounty.Request, AddressWithCountryAndCounty>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAddressWithCountryAndCounty(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddressWithCountryAndCounty Convert(Request request)
        {
            var address = new AddressWithCountryAndCounty
            {
                CareOf = request.CareOf.EmptyToNull(true),
                Street = request.Street.EmptyToNull(true),
                City = request.City.EmptyToNull(true),
                ZipCode = request.ZipCode.EmptyToNull(true),
                ZipPlus = request.ZipPlus.EmptyToNull(true),
                CountryType = Country.GetFor(request.CountryType)
            };

            if (address.CountryType != Country.UnitedStates)
            {
                address.ZipCode = address.ZipPlus = null;
                address.PostalCode = request.PostalCode.EmptyToNull(true);
                if (address.CountryType == Country.Unknown)
                {
                    address.State = State.Unknown;
                }

                if (address.CountryType == Country.Other)
                {
                    address.CountryName = request.CountryName.EmptyToNull(true);
                }
            }
            else
            {
                address.County = request.CountyName.EmptyToNull(true);
            }

            var countryStates = _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(address.CountryType).ToList();
            var state = State.GetFor(request.State);
            if (countryStates.Contains(state))
            {
                address.State = state;
            }

            return address;
        }

        protected override AddressWithCountryAndCounty Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressWithCountryAndCounty>
        {
            public Request([CanBeNull] AngularUsAddressModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName,
                    source?.CountryName,
                    source?.Country?.SelectedValue?.Key,
                    source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressRequestModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName,
                    source?.CountryName,
                    source?.Country?.SelectedValue?.Key,
                    source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressResponseModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.SelectedState,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName,
                    source?.CountryName,
                    source?.SelectedCountry,
                    source?.PostalCode)
            {
            }

            // ReSharper disable once MemberCanBePrivate.Global
            public Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countyName, string countryName, string countryType, string postalCode)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
                CountyName = countyName;
                CountryName = countryName;
                CountryType = countryType;
                PostalCode = postalCode;
            }

            public Request(RequestGlobalAddressModelWithCounty source)
                : this(source?.CareOf, source?.Street, source?.City, source?.StateKey, source?.ZipCode, source?.ZipPlus, source?.CountyName, source?.CountryName, source?.CountryKey, source?.PostalCode)
            {
            }

            public string CareOf { get; }
            public string City { get; }
            public string CountryName { get; }
            public string CountryType { get; }
            public string CountyName { get; }
            public string PostalCode { get; }
            public string State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}