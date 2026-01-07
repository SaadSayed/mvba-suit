using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetAccumailedAddressForReact : RequestHandler<GetAccumailedAddressForReact.Request, ReactResponseModel<ReactAccumailAddressResponseModel>>
    {
        private readonly IAccumailService _accumailService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAccumailedAddressForReact(
            IAccumailService accumailService)
        {
            _accumailService = accumailService;
        }

        private ReactResponseModel<ReactAccumailAddressResponseModel> Accumail(Request request)
        {
            var address = new ReactResponseModel<ReactAccumailAddressResponseModel>
            {
                Item = new ReactAccumailAddressResponseModel
                {
                    Street = request.Street,
                    ZipCode = request.ZipCode
                }
            };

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
                        address.Alert = Alert.Warning($"{accumailedAddress.Item2}");
                        return address;
                    }
                }
                catch (Exception exception)
                {
                    address.Alert = Alert.Failure(exception.Message, 500);
                    return address;
                }

                if (accumailedAddress.Item1.IsValid)
                {
                    address.Item.MapFrom(accumailedAddress.Item1);
                    address.Item.CountyName = accumailedAddress.Item1.CountyName;
                    var state = State.GetFor(accumailedAddress.Item1.State);
                    address.Item.State = new KeyAndDescriptionReactModel(state);
                    address.Alert = Alert.Success("");
                    return address;
                }

                address.Alert = Alert.Warning("Unable to accumail the address. Please verify the address.", 200); // https://github.com/mvbalaw/mvba-suit/issues/756#issuecomment-3138168697
            }
            catch (Exception exception)
            {
                address.Alert = Alert.Failure($"Unexpected Error encountered when trying to accumail the address: {exception.Message}", 500);
            }

            return address;
        }

        protected override ReactResponseModel<ReactAccumailAddressResponseModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out _))
            {
                return new ReactResponseModel<ReactAccumailAddressResponseModel>
                {
                    Alert = Alert.Success("")
                };
            }

            if (request.Street.IsNullOrEmpty(true))
            {
                return new ReactResponseModel<ReactAccumailAddressResponseModel>
                {
                    Alert = Alert.Success("")
                };
            }
            return Accumail(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<ReactAccumailAddressResponseModel>>
        {
            [TsNotNull, NotNull]
            public string Street { get; set; } = "";
            public string City { get; set; } = "";
            public string StateKey { get; set; } = "";
            public string ZipCode { get; set; } = "";
            public string ZipPlus { get; set; } = "";
        }
    }
}