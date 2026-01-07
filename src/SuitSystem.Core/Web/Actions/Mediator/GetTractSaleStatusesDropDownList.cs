using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetTractSaleStatusesDropDownList : RequestHandler<GetTractSaleStatusesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(TractSaleStatus x)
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
                Values = TractSaleStatus.GetAll()
                    .Where(x=>x.CanBeDisplayed) // <--- important  Reactivated and Removed are internal statuses that are only displayed in case/sale history events
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(TractSaleStatus selected = null)
            {
                Selected = selected;
            }

            public TractSaleStatus Selected { get; }
        }
    }
}