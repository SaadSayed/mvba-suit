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
    public sealed class GetCourtesyTitleTypesDropDownList : RequestHandler<GetCourtesyTitleTypesDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        [CanBeNull]
        public static DropDownListItemModel GetItem([CanBeNull] CourtesyTitleType x)
        {
            if (x is null)
            {
                return null;
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = CourtesyTitleType.GetAll()
                    .OrderBy(x => x.Description).Select(GetItem).ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(CourtesyTitleType selected = null)
            {
                Selected = selected;
            }

            public CourtesyTitleType Selected { get; }
        }
    }
}