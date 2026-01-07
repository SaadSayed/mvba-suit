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
    public sealed class GetCommonDefendantReact : RequestHandler<GetCommonDefendantReact.Request, ReactResponseModel<CommonDefendantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonDefendantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonDefendantReactModel Get(CommonDefendant commonDefendant)
        {
            return _mediator.Send(new ConvertToCommonDefendantReactModel.Request(commonDefendant)).Result;
        }

        protected override ReactResponseModel<CommonDefendantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonDefendantReactModel>
                {
                    Alert = alert
                };
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked

            return new ReactResponseModel<CommonDefendantReactModel>(Get(commonDefendant), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonDefendantReactModel>>
        {
            public Request([NotNull] string commonDefendantId)
            {
                CommonDefendantId = commonDefendantId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; }
        }
    }
}