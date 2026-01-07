using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToRavenUsAddress : RequestHandler<ConvertToRavenUsAddress.Request, RavenUsAddress>
    {
        [NotNull]
        private static RavenUsAddress Convert([CanBeNull]string careOf, [CanBeNull]string street, [CanBeNull]string city, [CanBeNull]State state, [CanBeNull]string zipCode, [CanBeNull]string zipPlus)
        {
            var address = new RavenUsAddress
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

        [NotNull]
        protected override RavenUsAddress Handle([NotNull] Request request)
        {
            return Convert(request.CareOf, request.Street, request.City, request.State, request.ZipCode, request.ZipPlus);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenUsAddress>
        {
            public Request([CanBeNull] AddressModel model)
                : this(model?.CareOf, model?.Street, model?.City, State.GetFor(!(model?.StateObj is null) ? model.StateObj.Key : model?.State), model?.ZipCode, model?.ZipPlus)
            {
            }

            public Request([CanBeNull] AngularUsAddressModel model)
                : this(model?.CareOf, model?.Street, model?.City, State.GetFor(model?.State?.SelectedValue?.Key), model?.ZipCode, model?.ZipPlus)
            {
            }

            // ReSharper disable once MemberCanBePrivate.Global
            public Request([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] State state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
            }

            public Request([CanBeNull] ReactUsAddressModel model)
                : this(model?.CareOf, model?.Street, model?.City, State.GetFor(model?.State.Key), model?.ZipCode, model?.ZipPlus)
            {
            }

            public Request([CanBeNull] RequestUsAddressModel model)
                : this(model?.CareOf, model?.Street, model?.City, State.GetFor(model?.StateKey), model?.ZipCode, model?.ZipPlus)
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
        }
    }
}