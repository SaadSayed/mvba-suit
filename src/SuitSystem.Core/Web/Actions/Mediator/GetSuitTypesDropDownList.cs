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
    public sealed class GetSuitTypesDropDownList : RequestHandler<GetSuitTypesDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(SuitType x)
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
                Values = SuitType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(SuitType selected = null)
            {
                Selected = selected;
            }

            public SuitType Selected { get; }
        }
    }
}