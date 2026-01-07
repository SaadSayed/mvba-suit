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
    public sealed class ConvertToAddressWithCountry : RequestHandler<ConvertToAddressWithCountry.Request, AddressWithCountry>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAddressWithCountry(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddressWithCountry Convert(Request request)
        {
            var addressWithCountry = new AddressWithCountry
            {
                CareOf = request.CareOf.EmptyToNull(true),
                Street = request.Street.EmptyToNull(true),
                City = request.City.EmptyToNull(true),
                ZipCode = request.ZipCode.EmptyToNull(true),
                ZipPlus = request.ZipPlus.EmptyToNull(true),
                CountryType = Country.GetFor(request.CountryType)
            };

            if (addressWithCountry.CountryType != Country.UnitedStates)
            {
                addressWithCountry.PostalCode = request.PostalCode.EmptyToNull(true);
                if (addressWithCountry.CountryType == Country.Unknown)
                {
                    addressWithCountry.State = State.Unknown;
                }

                if (addressWithCountry.CountryType == Country.Other)
                {
                    addressWithCountry.CountryName = request.CountryName.EmptyToNull(true);
                }
            }

            var state = State.GetFor(request.State);
            var countryStates = _mediator.GetStatesForCountryOrderedByDisplayOrderNumber(addressWithCountry.CountryType ?? state?.Country).ToList();
            if (!(state is null) && countryStates.Contains(state))
            {
                addressWithCountry.State = state;
                if (request.CountryType is null)
                {
                    addressWithCountry.CountryType = state.Country;
                }
            }

            return addressWithCountry;
        }

        protected override AddressWithCountry Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressWithCountry>
        {
            public Request([CanBeNull] AddressRequestModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountryName,
                    source?.Country?.SelectedValue?.Key,
                    source?.PostalCode)
            {
            }

            public Request([CanBeNull] AngularUsAddressModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountryName,
                    source?.Country?.SelectedValue?.Key,
                    source?.PostalCode)
            {
            }

            public Request([CanBeNull] RequestGlobalAddressModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.StateKey,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountryName,
                    source?.CountryKey,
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
                    source?.CountryName,
                    source?.SelectedCountry,
                    source?.PostalCode)
            {
            }

            // ReSharper disable once MemberCanBePrivate.Global
            public Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countryName, string countryType, string postalCode)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
                CountryName = countryName;
                CountryType = countryType;
                PostalCode = postalCode;
            }

            // public Request(ReactGlobalAddressModel source)
            //     : this(source?.CareOf, source?.Street, source?.City, source?.State.Key, source?.ZipCode, source?.ZipPlus, source?.CountryName, source?.Country.Key, source?.PostalCode)
            // {
            // }

            public string CareOf { get; }
            public string City { get; }
            public string CountryName { get; }
            public string CountryType { get; }
            public string PostalCode { get; }
            public string State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}