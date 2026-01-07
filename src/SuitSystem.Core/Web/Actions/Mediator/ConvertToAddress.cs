using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToAddress : RequestHandler<ConvertToAddress.Request, Address>
    {
        public static Address Convert(string careOf, string street, string city, State state, string zipCode, string zipPlus)
        {
            var address = new Address
            {
                CareOf = careOf.EmptyToNull(true),
                Street = street.EmptyToNull(true),
                City = city.EmptyToNull(true),
                State = state,
                ZipCode = zipCode.EmptyToNull(true),
                ZipPlus = zipPlus.EmptyToNull(true)
            };
            return address;
        }

        protected override Address Handle(Request request)
        {
            return Convert(request.CareOf, request.Street, request.City, request.State, request.ZipCode, request.ZipPlus);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Address>
        {
            public Request(AddressModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    (model?.StateObj?.Key ?? model?.State) is null
                        ? null
                        : State.GetFor(model.StateObj?.Key ?? model.State),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            public Request(AngularUsAddressModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    model?.State?.SelectedValue?.Key is null
                        ? null
                        : State.GetFor(model.State.SelectedValue.Key),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            public Request([CanBeNull] AddressRequestModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    model?.State?.SelectedValue?.Key is null
                        ? null
                        : State.GetFor(model.State.SelectedValue.Key),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            public Request(AddressResponseModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    model?.SelectedState is null
                        ? null
                        : State.GetFor(model.SelectedState),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            public Request([CanBeNull] FlatUsAddressModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    model?.StateKey is null
                        ? null
                        : State.GetFor(model.StateKey),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            public Request([CanBeNull] RequestUsAddressModel model)
                : this(model?.CareOf,
                    model?.Street,
                    model?.City,
                    model?.StateKey is null
                        ? null
                        : State.GetFor(model.StateKey),
                    model?.ZipCode,
                    model?.ZipPlus)
            {
            }

            // ReSharper disable once MemberCanBePrivate.Global
            public Request(string careOf, string street, string city, State state, string zipCode, string zipPlus)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
            }

            public string CareOf { get; }
            public string City { get; }
            public State State { get; }
            public string Street { get; }
            public string ZipCode { get; }
            public string ZipPlus { get; }
        }
    }
}