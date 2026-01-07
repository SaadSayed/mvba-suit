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
    public sealed class GetReasonToRemoveTractFromSalesRadioButtonList : RequestHandler<GetReasonToRemoveTractFromSalesRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        public static RadioButtonListItemModel GetItem(ReasonToRemoveTractFromSale x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Key, x.Description);
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            return new SemanticRadioButtonListModel
            {
                SelectedKey = GetItem(request.Selected).Key,
                Values = ReasonToRemoveTractFromSale.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(ReasonToRemoveTractFromSale selected = null)
            {
                Selected = selected;
            }

            public ReasonToRemoveTractFromSale Selected { get; }
        }
    }
}