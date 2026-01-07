using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetAccumailedAddressForAngular : RequestHandler<GetAccumailedAddressForAngular.Request, AngularUsAddressModel>
    {
        private readonly IAccumailService _accumailService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAccumailedAddressForAngular(
            IAccumailService accumailService)
        {
            _accumailService = accumailService;
        }

        private AngularUsAddressModel Accumail(Request request)
        {
            var accumailableAddress = request.ToNonNull().MapTo<AccuMailableAddress>();
            if (!(request.StateKey is null))
            {
                var state = State.GetFor(request.StateKey);
                accumailableAddress.State = state is null ? "" : state.StateCode;
            }

            try
            {
                Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification> accumailedAddress;
                try
                {
                    accumailedAddress = _accumailService.GetAccumailedAddress(accumailableAddress);
                    if (!accumailedAddress.Item2.IsValid)
                    {
                        var result = request.MapTo<AngularUsAddressModel>();
                        result.Alert = Alert.Failure($"{accumailedAddress}");
                        return result;
                    }
                }
                catch (Exception exception)
                {
                    var result = request.MapTo<AngularUsAddressModel>();
                    result.Alert = Alert.Failure(exception.Message, 500);
                    return result;
                }

                if (accumailedAddress.Item1.IsValid)
                {
                    var state = State.GetFor(accumailedAddress.Item1.State);
                    var result = accumailedAddress.Item1.MapTo<AngularUsAddressModel>();
                    result.State = new SemanticDropDownListModel
                    {
                        SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
                    };
                    result.Alert = Alert.Success("");
                    return result;
                }

                {
                    var result = MapRequestToAddress2Model(request);
                    return result;
                }
            }
            catch (Exception exception)
            {
                var result = request.MapTo<AngularUsAddressModel>();
                result.Alert = Alert.Failure($"Unexpected Error encountered when trying to accumail the address: {exception.Message}", 500);
                return result;
            }
        }

        public static AngularUsAddressModel MapRequestToAddress2Model(Request request)
        {
            var result = request.MapTo<AngularUsAddressModel>();
            var state = State.GetFor(request.StateKey);
            result.State = new SemanticDropDownListModel
            {
                SelectedValue = GetStateDropDownListForCountryAngular.GetItem(state)
            };
            result.Alert = Alert.Failure("Unable to accumail the address. Please verify the address.");
            return result;
        }

        protected override AngularUsAddressModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularUsAddressModel
                {
                    Alert = alert
                };
            }
            return Accumail(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularUsAddressModel>
        {
            public Request()
            {
                // for AddressController.AccumailAddress
            }

            public Request([CanBeNull] AngularUsAddressModel returnAddress)
            {
                Street = returnAddress?.Street;
                City = returnAddress?.City;
                StateKey = returnAddress?.State?.SelectedValue?.Key;
                ZipCode = returnAddress?.ZipCode;
                ZipPlus = returnAddress?.ZipPlus;
            }

            public Request([CanBeNull] AddressRequestModel returnAddress)
            {
                Street = returnAddress?.Street;
                City = returnAddress?.City;
                StateKey = returnAddress?.State?.SelectedValue?.Key;
                ZipCode = returnAddress?.ZipCode;
                ZipPlus = returnAddress?.ZipPlus;
            }

            public Request([CanBeNull] RequestUsAddressModel returnAddress)
            {
                Street = returnAddress?.Street;
                City = returnAddress?.City;
                StateKey = returnAddress?.StateKey;
                ZipCode = returnAddress?.ZipCode;
                ZipPlus = returnAddress?.ZipPlus;
            }

            [TsNotNull, CanBeNull]
            public string Street { get; set; }
            public string City { get; set; }
            public string StateKey { get; set; }
            public string ZipCode { get; set; }
            public string ZipPlus { get; set; }
        }
    }
}