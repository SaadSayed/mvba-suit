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
    public sealed class GetCommonDefendantAngular : RequestHandler<GetCommonDefendantAngular.Request, CommonDefendantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonDefendantAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonDefendantAngularModel Get(CommonDefendant commonDefendant)
        {
            return _mediator.Send(new ConvertToCommonDefendantAngularModel.Request(commonDefendant)).Result;
        }

        protected override CommonDefendantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CommonDefendantAngularModel
                {
                    Alert = alert
                };
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked

            return Get(commonDefendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantAngularModel>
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