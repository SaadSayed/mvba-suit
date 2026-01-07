using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCommonClaimsAgentReact : RequestHandler<GetCommonClaimsAgentReact.Request, ReactResponseModel<CommonClaimsAgentReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonClaimsAgentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonClaimsAgentReactModel> Edit(RavenCommonClaimsAgent agent)
        {
            var model = _mediator.Send(new ConvertToCommonClaimsAgentReactModel.Request(agent)).Result;
            return new ReactResponseModel<CommonClaimsAgentReactModel>(model, Alert.Success(""));
        }

        protected override ReactResponseModel<CommonClaimsAgentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonClaimsAgentReactModel>(null, alert);
            }

            var agent = _mediator.GetCommonClaimsAgent(request.Id); // checked

            return Edit(agent);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonClaimsAgentReactModel>>, IHaveId
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.CommonClaimsAgent)]
            public string Id { get; }
        }
    }
}