using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAddressWithCounty : RequestHandler<ConvertToAddressWithCounty.Request, AddressWithCounty>
    {
        private static AddressWithCounty Convert(Request request)
        {
            return new AddressWithCounty
            {
                CareOf = request.CareOf.EmptyToNull(true),
                Street = request.Street.EmptyToNull(true),
                City = request.City.EmptyToNull(true),
                County = request.CountyName.EmptyToNull(true),
                State = State.GetFor(request.State),
                ZipCode = request.ZipCode.EmptyToNull(true),
                ZipPlus = request.ZipPlus.EmptyToNull(true)
            };
        }

        protected override AddressWithCounty Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddressWithCounty>
        {
            public Request([CanBeNull] AngularUsAddressModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName)
            {
            }
            public Request([CanBeNull] RequestUsAddressModelWithCounty source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.StateKey,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName)
            {
            }

            public Request([CanBeNull] AddressRequestModel source)
                : this(source?.CareOf,
                    source?.Street,
                    source?.City,
                    source?.State?.SelectedValue?.Key,
                    source?.ZipCode,
                    source?.ZipPlus,
                    source?.CountyName)
            {
            }

            // ReSharper disable once MemberCanBePrivate.Global
            public Request(string careOf, string street, string city, string state, string zipCode, string zipPlus, string countyName)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
                CountyName = countyName;
            }

            public string CareOf { get; }
            public string City { get; }
            public string CountyName { get; }
            public string State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}