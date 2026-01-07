using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCurrentUserWorkingSetsListModel : RequestHandler<GetCurrentUserWorkingSetsListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentUserWorkingSetsListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel Handle(Request request)
        {
            var user = _mediator.CurrentUser();
            var workingSets = _mediator.Send(new GetWorkingSetsForUserAngular.Request(user)).Result;
            return new ListModel(workingSets.WorkingSets.Values);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}