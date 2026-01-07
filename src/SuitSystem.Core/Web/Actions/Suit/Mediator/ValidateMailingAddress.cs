using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ValidateMailingAddress : RequestHandler<ValidateMailingAddress.Request, Alert>
    {
        public const string StreetCityStateAndZipCodeCannotBeBlankInMailingAddress = "Street, city, state and zip code cannot be blank in mailing address";
        public const string CountryCannotBeBlankInMailingAddress = "Country cannot be blank in mailing address";

        private static Alert Validate(Request request)
        {
            if (string.IsNullOrEmpty(request.CountryType))
            {
                return Alert.Failure(CountryCannotBeBlankInMailingAddress);
            }

            if (request.CountryType != Country.UnitedStates.Key)
            {
                return Alert.Empty(); // don't check non-US address info
            }

            if (string.IsNullOrEmpty(request.Street) &&
                string.IsNullOrEmpty(request.City) &&
                string.IsNullOrEmpty(request.State) &&
                string.IsNullOrEmpty(request.ZipCode))
            {
                return Alert.Empty(); // all empty
            }

            // given any must have all
            if (string.IsNullOrEmpty(request.Street) ||
                string.IsNullOrEmpty(request.City) ||
                string.IsNullOrEmpty(request.State)  ||
                string.IsNullOrEmpty(request.ZipCode))
            {
                return Alert.Failure(StreetCityStateAndZipCodeCannotBeBlankInMailingAddress);
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Validate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([CanBeNull] AngularUsAddressModel source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State?.SelectedValue?.Key, source?.ZipCode, source?.ZipPlus, source?.CountryName, source?.Country?.SelectedValue?.Key, source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressRequestModel source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State?.SelectedValue?.Key, source?.ZipCode, source?.ZipPlus, source?.CountryName, source?.Country?.SelectedValue?.Key, source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressResponseModel source)
                : this(source?.CareOf, source?.Street, source?.City, source?.SelectedState, source?.ZipCode, source?.ZipPlus, source?.CountryName, source?.SelectedCountry, source?.PostalCode)
            {
            }

            public Request(AddressWithCountry addressWithCountry)
                : this(addressWithCountry?.CareOf, addressWithCountry?.Street, addressWithCountry?.City, addressWithCountry?.State?.Key, addressWithCountry?.ZipCode, addressWithCountry?.ZipPlus, addressWithCountry?.CountryName, addressWithCountry?.CountryType?.Key, addressWithCountry?.PostalCode)
            {
            }

            private Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countryName, string countryType, string postalCode)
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