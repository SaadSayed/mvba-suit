using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using Address = SuitSystem.Core.Domain.Address;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToReactUsAddressModel : RequestHandler<ConvertToReactUsAddressModel.Request, ReactUsAddressModel>
    {
        [NotNull]
        private static ReactUsAddressModel Convert([NotNull] Request request)
        {
            var model = new ReactUsAddressModel(request.CareOf, request.Street, request.City, request.State, request.ZipCode, request.ZipPlus);
            return model;
        }

        [NotNull]
        protected override ReactUsAddressModel Handle([NotNull]Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactUsAddressModel>
        {
            // ReSharper disable once MemberCanBePrivate.Global
            public Request([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] string state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus)
                : this(careOf, street, city, State.GetFor(state), zipCode, zipPlus)
            {
            }

            [System.Diagnostics.DebuggerStepThrough]
            private Request([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] State state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus)
            {
                CareOf = careOf;
                Street = street;
                City = city;
                State = state == State.Unknown ? null : state;
                ZipCode = zipCode;
                ZipPlus = zipPlus;
            }

            public Request([CanBeNull] Address source = null)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] RavenUsAddress source = null)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] AngularUsAddressModel source = null)
                : this(source?.CareOf, source?.Street, source?.City, source?.State?.SelectedValue?.Key, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([CanBeNull] Core.Common.Messaging.SuitSystem.Messages.Address source)
                : this(source?.CareOf, source?.Street, source?.City, source?.State, source?.ZipCode, source?.ZipPlus)
            {
            }

            public Request([NotNull] Owner currentOwner)
                : this(currentOwner.Address?.CareOf, currentOwner.Address?.Street, currentOwner.Address?.City, currentOwner.Address?.State, currentOwner.Address?.ZipCode, currentOwner.Address?.ZipPlus)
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