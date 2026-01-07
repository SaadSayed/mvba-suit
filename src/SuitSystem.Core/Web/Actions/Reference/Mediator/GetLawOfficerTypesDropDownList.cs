using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetLawOfficerTypesDropDownList : RequestHandler<GetLawOfficerTypesDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(LawOfficerType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = LawOfficerType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber).Select(GetItem).ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(LawOfficerType selected = null)
            {
                Selected = selected;
            }

            public LawOfficerType Selected { get; }
        }
    }
}