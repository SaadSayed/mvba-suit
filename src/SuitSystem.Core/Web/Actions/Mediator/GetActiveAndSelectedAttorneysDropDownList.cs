using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetActiveAndSelectedAttorneysDropDownList : RequestHandler<GetActiveAndSelectedAttorneysDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetActiveAndSelectedAttorneysDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        public static KeyValue GetItem(Attorney x)
        {
            if (x is null)
            {
                return null;
            }

            return new KeyValue(x.Id, x.Key, x.Name);
        }

        protected override DropDownListModel Handle(Request request)
        {
            return new DropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.GetAllAttorneys()
                    .Where(x => x.Active || x == request.Selected)
                    .OrderBy(x => x.Name)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(Attorney selected = null)
            {
                Selected = selected;
            }

            public Attorney Selected { get; }
        }
    }
}