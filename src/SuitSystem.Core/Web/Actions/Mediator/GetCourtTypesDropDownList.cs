using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCourtTypesDropDownList : RequestHandler<GetCourtTypesDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCourtTypesDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static DropDownListItemModel GetItem(CourtType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            return new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.Send(new GetCourtTypesOrderedByDescription.Request()).Result.Select(GetItem).ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(CourtType selected = null)
            {
                Selected = selected;
            }

            public CourtType Selected { get; }
        }
    }
}