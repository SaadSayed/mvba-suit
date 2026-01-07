using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCommonServicePartyInfoAngular : RequestHandler<GetCommonServicePartyInfoAngular.Request, CommonServicePartyLookupResponse>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonServicePartyInfoAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonServicePartyLookupResponse Get(CommonServiceParty commonServiceParty)
        {
            var commonServicePartyLookupResponse = new CommonServicePartyLookupResponse
            {
                ServiceAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(commonServiceParty.ServiceAddress)).Result,
                ServiceParty = commonServiceParty.ServiceParty,
                ServicePartyType = commonServiceParty.ServicePartyType is null
                    ? new KeyValue()
                    : GetServicePartyTypesDropDownList.GetItem(commonServiceParty.ServicePartyType).ToKeyValue()
            };

            return commonServicePartyLookupResponse;
        }

        protected override CommonServicePartyLookupResponse Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CommonServicePartyLookupResponse
                {
                    Alert = alert
                };
            }

            var commonServiceParty = _mediator.GetCommonServiceParty(request.CommonServicePartyId); // checked

            return Get(commonServiceParty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServicePartyLookupResponse>
        {
            public Request([NotNull] string commonServicePartyId)
            {
                CommonServicePartyId = commonServicePartyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonServiceParty))]
            public string CommonServicePartyId { get; }
        }
    }
}