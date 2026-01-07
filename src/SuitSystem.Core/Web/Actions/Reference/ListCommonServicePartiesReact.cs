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
    public sealed class ListCommonServicePartiesReact : RequestHandler<ListCommonServicePartiesReact.Request, ReactResponseListModel<CommonServicePartyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonServicePartiesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<CommonServicePartyReactModel> Handle(Request request)
        {
            var commonServiceParties = _mediator
                .GetAllCommonServiceParties()
                .OrderBy(x => x.Description)
                .Select(x => _mediator.Send(new ConvertToCommonServicePartyReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<CommonServicePartyReactModel>(commonServiceParties, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<CommonServicePartyReactModel>>
        {
        }
    }
}