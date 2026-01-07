using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseFeeTypesDropDownList : RequestHandler<GetSuitCaseFeeTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(SuitCaseFeeType x)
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
                Values = SuitCaseFeeType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(SuitCaseFeeType selected = null)
            {
                Selected = selected;
            }

            public SuitCaseFeeType Selected { get; }
        }
    }
}