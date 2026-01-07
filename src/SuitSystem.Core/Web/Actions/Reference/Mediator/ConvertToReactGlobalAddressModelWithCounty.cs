using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using Address = SuitSystem.Core.Domain.Address;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReactGlobalAddressModelWithCounty : RequestHandler<ConvertToReactGlobalAddressModelWithCounty.Request, ReactGlobalAddressModelWithCounty>
    {
        private static ReactGlobalAddressModelWithCounty Convert(Request request)
        {
            var addressModel = request.MapTo<ReactGlobalAddressModelWithCounty>();
            addressModel.ZipPlus = addressModel.ZipPlus ?? "";
            addressModel.State = new KeyAndDescriptionReactModel(request.State);

            if (!(request.CountryType is null))
            {
                addressModel.Country = new KeyAndDescriptionReactModel(request.CountryType.OrDefault());
                addressModel.PostalCode = request.PostalCode;
                addressModel.State = new KeyAndDescriptionReactModel(request.State);
            }

            addressModel.CountyName = request.CountyName;
            return addressModel;
        }

        protected override ReactGlobalAddressModelWithCounty Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactGlobalAddressModelWithCounty>
        {
            private Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countyName = null, string countryName = null, Country countryType = null, string postalCode = null, bool includeOther = true)
                : this(careOf, street, city, State.GetFor(state), zipCode, zipPlus, countyName, countryName, countryType, postalCode, includeOther)
            {
            }

            [System.Diagnostics.DebuggerStepThrough]
            private Request(string careOf, string street, string city, State state, string zipCode, string zipPlus, string countyName = null, string countryName = null, Country countryType = null, string postalCode = null, bool includeOther = true)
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
                IncludeOther = includeOther;
            }

            public Request([CanBeNull] AddressWithCounty source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, source?.County)
            {
            }

            public Request([CanBeNull] Address source = null)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] RavenUsAddress source = null)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] Core.Common.Messaging.SuitSystem.Messages.Address source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] AddressWithCountry source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, countryName:source?.CountryName, countryType:source?.CountryType ?? Country.UnitedStates, postalCode:source?.PostalCode)
            {
            }

            public Request([CanBeNull] RavenAddressWithCountry source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, countryName:source?.CountryName, countryType:source?.CountryType ?? Country.UnitedStates, postalCode:source?.PostalCode)
            {
            }

            public Request([CanBeNull] RavenAddressWithCountryAndCounty source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, source?.County, source?.CountryName, source?.CountryType ?? Country.UnitedStates, source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressWithCountryAndCounty source, bool includeOther = true)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, source?.County, source?.CountryName, source?.CountryType ?? Country.UnitedStates, source?.PostalCode, includeOther)
            {
            }

            public Request([NotNull] Owner currentOwner)
                : this(currentOwner.Address?.CareOf, currentOwner.Address?.Street, currentOwner.Address?.City, currentOwner.Address?.State, currentOwner.Address?.ZipCode, currentOwner.Address?.ZipPlus)
            {
            }

            public string CareOf { get; }
            public string City { get; }
            public string CountryName { get; }
            public Country CountryType { get; }
            public string CountyName { get; }
            public bool IncludeOther { get; }
            public string PostalCode { get; }
            public State State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}