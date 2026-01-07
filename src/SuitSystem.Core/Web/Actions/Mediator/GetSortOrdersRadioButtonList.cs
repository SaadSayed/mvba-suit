using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSortOrdersRadioButtonList : RequestHandler<GetSortOrdersRadioButtonList.Request, SemanticRadioButtonListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static RadioButtonListItemModel GetItem(SortOrder x)
        {
            if (x is null)
            {
                return new RadioButtonListItemModel();
            }

            return new RadioButtonListItemModel(x.Key, x.Description);
        }

        protected override SemanticRadioButtonListModel Handle(Request request)
        {
            var sortOrders = SortOrder.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();
            var @default = SortOrder.GetDefault();
            return new SemanticRadioButtonListModel
            {
                SelectedKey = GetItem(@default).Key,
                Values = sortOrders.Where(x => x.Entities.Contains(request.Entity))
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticRadioButtonListModel>
        {
            public Request(string entity)
            {
                Entity = entity;
            }

            public string Entity { get; }
        }
    }
}