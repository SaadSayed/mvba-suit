using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCommonServicePartiesAngular : RequestHandler<ListCommonServicePartiesAngular.Request, ListModel<CommonServicePartyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCommonServicePartiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<CommonServicePartyListItemModel> Handle(Request request)
        {
            var commonServiceParties = _mediator
                .GetAllCommonServiceParties()
                .OrderBy(x => x.Description)
                .Select(x => _mediator.Send(new ConvertToCommonServicePartyListItemModel.Request(x)).Result)
                .ToList();
            return new ListModel<CommonServicePartyListItemModel>(commonServiceParties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<CommonServicePartyListItemModel>>
        {
        }
    }
}