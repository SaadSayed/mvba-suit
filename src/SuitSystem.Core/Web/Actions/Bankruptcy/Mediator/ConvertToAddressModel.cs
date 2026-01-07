using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAddressModel : RequestHandler<ConvertToAddressModel.Request, AddressModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToAddressModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddressModel Convert(Request request)
        {
            var addressModel = new AddressModel
            {
                States = _mediator.Send(new GetStateDropDownListForCountryAngular.Request { CountryKey = Country.UnitedStates.Key }).Result.Values.ToKeyValue().ToList()
            };
            if (!(request.CountryName is null))
            {
                var countryType = request.CountryType.OrDefault();
                addressModel.Country = CountriesDropDownList.GetItem(countryType).ToKeyValue();
                addressModel.Countries = _mediator.Send(new GetCountriesOrderedByDisplayOrderNumber.Request()).Result.ThatAreSupportedByEfileTexas().Select(CountriesDropDownList.GetItem).ToKeyValue().ToList();
            }

            addressModel.CareOf = request.CareOf;
            addressModel.Street = request.Street;
            addressModel.City = request.City;
            addressModel.State = State.GetNonNullStateCode(request.State);
            addressModel.StateObj = GetStateDropDownListForCountryAngular.GetItem(request.State).ToKeyValue();
            addressModel.ZipCode = request.ZipCode;
            addressModel.ZipPlus = request.ZipPlus ?? "";
            addressModel.CountyName = request.CountyName;
            return addressModel;
        }

        protected override AddressModel Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressModel>
        {
            public Request([CanBeNull] AddressWithCountryAndCounty source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, source?.County, source?.CountryName, source?.CountryType ?? Country.UnitedStates, source?.PostalCode)
            {
            }

            public Request([CanBeNull] AddressWithCounty source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus, source?.County)
            {
            }

            public Request([CanBeNull] Address source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            [System.Diagnostics.DebuggerStepThrough]
            private Request(string careOf, string street, string city, State state, string zipCode, string zipPlus, string countyName = null, string countryName = null, Country countryType = null, string postalCode = null)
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

            public string CareOf { get; }
            public string City { get; }
            public string CountryName { get; }
            public Country CountryType { get; }
            public string CountyName { get; }
            public string PostalCode { get; }
            public State State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}