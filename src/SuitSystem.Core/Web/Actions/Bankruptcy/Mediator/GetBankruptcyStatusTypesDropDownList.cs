using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyStatusTypesDropDownList : RequestHandler<GetBankruptcyStatusTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(BankruptcyStatusType x)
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
                Values = BankruptcyStatusType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(BankruptcyStatusType selected = null)
            {
                Selected = selected;
            }

            public BankruptcyStatusType Selected { get; }
        }
    }
}