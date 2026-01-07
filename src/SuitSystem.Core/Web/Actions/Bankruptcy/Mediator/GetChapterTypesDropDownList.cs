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
    public sealed class GetChapterTypesDropDownList : RequestHandler<GetChapterTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(ChapterType x)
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
                Values = ChapterType.GetAll()
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(ChapterType selected = null)
            {
                Selected = selected;
            }

            public ChapterType Selected { get; }
        }
    }
}