using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonClaimsAgentsReact : RequestHandler<ListCommonClaimsAgentsReact.Request, ReactResponseListModel<CommonClaimsAgentReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonClaimsAgentsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<CommonClaimsAgentReactModel> Handle(Request request)
        {
            var models = _mediator.GetAllCommonClaimsAgents()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.AgentName)
                .Select(x => _mediator.Send(new ConvertToCommonClaimsAgentReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<CommonClaimsAgentReactModel>(models, Alert.Success(""));
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CommonClaimsAgentReactModel>>
        {
        }
    }
}