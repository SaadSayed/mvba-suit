using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using Address = SuitSystem.Core.Domain.Address;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAngularUsAddressModel : RequestHandler<ConvertToAngularUsAddressModel.Request, AngularUsAddressModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAngularUsAddressModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularUsAddressModel Convert(Request request)
        {
            var addressModel = request.MapTo<AngularUsAddressModel>();
            addressModel.ZipPlus = addressModel.ZipPlus ?? "";
            addressModel.State = new SemanticDropDownListModel(_mediator.Send(new GetStateDropDownListForCountryAngular.Request { CountryKey = request.CountryType.OrDefault().Key, StateKey = request.State?.Key }).Result);
            if (!(request.CountryType is null))
            {
                var defaultCountry = request.State?.Country ?? Country.GetDefault();
                var countries = request.IncludeOther
                    ? _mediator.Send(new GetCountriesOrderedByDisplayOrderNumber.Request()).Result
                    : _mediator.Send(new GetCountriesOrderedByDisplayOrderNumber.Request()).Result.ThatAreSupportedByEfileTexas();
                addressModel.Country = new SemanticDropDownListModel
                {
                    Values = countries.Select(CountriesDropDownList.GetItem).ToList(),
                    SelectedValue = CountriesDropDownList.GetItem(defaultCountry)
                };
                addressModel.PostalCode = request.PostalCode;
                addressModel.Country.SelectedValue = CountriesDropDownList.GetItem(request.CountryType);
            }

            addressModel.CountyName = request.CountyName;

            return addressModel;
        }

        protected override AngularUsAddressModel Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularUsAddressModel>
        {
            // ReSharper disable once MemberCanBePrivate.Global
            public Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countyName = null, string countryName = null, Country countryType = null, string postalCode = null, bool includeOther = true)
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

            public Request([CanBeNull] Owner currentOwner)
                : this(currentOwner?.Address?.CareOf, currentOwner?.Address?.Street, currentOwner?.Address?.City, currentOwner?.Address?.State, currentOwner?.Address?.ZipCode, currentOwner?.Address?.ZipPlus)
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