using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListUSAttorneysAngular : RequestHandler<ListUSAttorneysAngular.Request, ListModel<USAttorneyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUSAttorneysAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<USAttorneyListItemModel> Handle(Request request)
        {
            var usAttorneys = _mediator
                .GetAllUsAttorneys()
                .OrderBy(x => x.District)
                .ThenBy(x => x.Division)
                .Select(x => _mediator.Send(new ConvertToUsAttorneyList.Request(x)).Result)
                .ToList();
            return new ListModel<USAttorneyListItemModel>(usAttorneys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<USAttorneyListItemModel>>
        {
        }
    }
}