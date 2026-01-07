using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetBTotalsBucketTypesDropDownList : RequestHandler<GetBTotalsBucketTypesDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(BTotalsBucketType x)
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
                Values = BTotalsBucketType.GetAll()
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(BTotalsBucketType selected = null)
            {
                Selected = selected;
            }

            public BTotalsBucketType Selected { get; }
        }
    }
}