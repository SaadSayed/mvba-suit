using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCommonServicePartyReact : RequestHandler<GetCommonServicePartyReact.Request, ReactResponseModel<CommonServicePartyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonServicePartyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonServicePartyReactModel Get(CommonServiceParty commonServiceParty)
        {
            var model = _mediator.Send(new ConvertToCommonServicePartyReactModel.Request(commonServiceParty)).Result;
            return model;
        }

        protected override ReactResponseModel<CommonServicePartyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonServicePartyReactModel>
                {
                    Alert = alert
                };
            }

            var commonServiceParty = _mediator.GetCommonServiceParty(request.CommonServicePartyId); // checked

            return new ReactResponseModel<CommonServicePartyReactModel>(Get(commonServiceParty), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonServicePartyReactModel>>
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