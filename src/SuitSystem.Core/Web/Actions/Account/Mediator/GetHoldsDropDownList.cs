using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldsDropDownList : RequestHandler<GetHoldsDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetHoldsDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        public static DropDownListItemModel GetItem(Hold x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Name);
        }

        public static DropDownListItemModel GetItem(PropertyAccountHoldModel propertyAccountHoldModel)
        {
            if (propertyAccountHoldModel is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(propertyAccountHoldModel.HoldKey, propertyAccountHoldModel.HoldName);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = _mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(Hold selected = null)
            {
                Selected = selected;
            }

            public Hold Selected { get; }
        }
    }
}