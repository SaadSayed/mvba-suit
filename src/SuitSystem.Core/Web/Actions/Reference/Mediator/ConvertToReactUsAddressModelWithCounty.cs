using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReactUsAddressModelWithCounty : RequestHandler<ConvertToReactUsAddressModelWithCounty.Request, ReactUsAddressModelWithCounty>
    {
        [NotNull]
        private static ReactUsAddressModelWithCounty Convert([NotNull] Request request)
        {
            var model = new ReactUsAddressModelWithCounty(request.CareOf, request.Street, request.City, request.State, request.ZipCode, request.ZipPlus, request.CountyName);
            return model;
        }

        [NotNull]
        protected override ReactUsAddressModelWithCounty Handle([NotNull]Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactUsAddressModelWithCounty>
        {
            // ReSharper disable once MemberCanBePrivate.Global
            public Request([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] string state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus, [CanBeNull]string countyName)
                : this(careOf, street, city, State.GetFor(state), zipCode, zipPlus, countyName)
            {
            }

            [System.Diagnostics.DebuggerStepThrough]
            private Request([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] State state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus, [CanBeNull] string countyName)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state == State.Unknown ? null : state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
                CountyName = countyName;
            }


            public Request([CanBeNull] AddressWithCounty address)
                : this(address?.CareOf, address?.Street, address?.City, address?.State, address?.ZipCode, address?.ZipPlus, address?.County)
            {
            }

            [CanBeNull]
            public string CareOf { get; }
            [CanBeNull]
            public string City { get; }
            [CanBeNull]
            public State State { get; }
            [CanBeNull]
            public string Street { get; }
            [CanBeNull]
            public string ZipCode { get; }
            [CanBeNull]
            public string ZipPlus { get; }
            [CanBeNull]
            public string CountyName { get; set; }
        }
    }
}