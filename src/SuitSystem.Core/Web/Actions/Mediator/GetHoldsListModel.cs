using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldsListModel : RequestHandler<GetHoldsListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetHoldsListModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ListItem GetItem(Hold hold)
        {
            return new ListItem(hold.Key, hold.Name);
        }

        private IEnumerable<ListItem> Get()
        {
            var items = _mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result
                .Select(GetItem)
                .ToArray();
            return items;
        }

        protected override ListModel Handle(Request request)
        {
            return new ListModel(Get());
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}