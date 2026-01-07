using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToRequestUsAddressModel : RequestHandler<ConvertToRequestUsAddressModel.Request, RequestUsAddressModel>
    {
        [NotNull]
        private static RequestUsAddressModel Convert([CanBeNull]string careOf, [CanBeNull]string street, [CanBeNull]string city, [CanBeNull]State state, [CanBeNull]string zipCode, [CanBeNull]string zipPlus)
        {
            var address = new RequestUsAddressModel
            {
                CareOf = careOf.EmptyToNull(true),
                Street = street.EmptyToNull(true),
                City = city.EmptyToNull(true),
                StateKey = state?.Key,
                ZipCode = zipCode.EmptyToNull(true),
                ZipPlus = zipPlus.EmptyToNull(true)
            };
            return address;
        }

        [NotNull]
        protected override RequestUsAddressModel Handle([NotNull] Request request)
        {
            return Convert(request.CareOf, request.Street, request.City, request.State, request.ZipCode, request.ZipPlus);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RequestUsAddressModel>
        {
            public Request([CanBeNull] RavenUsAddress model)
                : this(model?.CareOf, model?.Street, model?.City, model?.State, model?.ZipCode, model?.ZipPlus)
            {
            }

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
                : this(model?.CareOf.EmptyToNull(true), model?.Street.EmptyToNull(true), model?.City.EmptyToNull(true), State.GetFor(model?.State.Key), model?.ZipCode.EmptyToNull(true), model?.ZipPlus.EmptyToNull(true))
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