using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetHoldsReactListItemArray : RequestHandler<GetHoldsReactListItemArray.Request, ReactListItem[]>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetHoldsReactListItemArray(IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        public static IEnumerable<Hold> TryGetSelectedHolds(ReactListItem[] items)
        {
            if (items is null)
            {
                return new List<Hold>();
            }

            var selectedValues = items.Where(x => x.IsSelected).ToList();
            if (!selectedValues.Any())
            {
                return new List<Hold>();
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var lookup = mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result.ToDictionary(x => x.Key);
            var keys = selectedValues.Select(x => x.Id).ToList();
            return keys.Select(x => lookup[x]).ToList();
        }

        [NotNull]
        public static IEnumerable<Hold> TryGetSelectedHolds(IList<string> selectedKeys)
        {
            if (selectedKeys is null)
            {
                return new List<Hold>();
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var lookup = mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result.ToDictionary(x => x.Key);
            var list = selectedKeys.Where(x => lookup.ContainsKey(x)).Select(x => lookup[x]).ToList();
            return list;
        }

        private static ReactListItem GetItem(Hold hold, bool selected)
        {
            return new ReactListItem
            {
                Id = hold.Key,
                Label = hold.Name,
                IsSelected = selected
            };
        }

        private ReactListItem[] Get(Request request)
        {
            var selectedItems = request.SelectedKeys.ToDictionary(x => x);
            var items = _mediator.Send(new GetUserSelectableHoldsOrderedByPriority.Request()).Result
                .Select(x => GetItem(x, selectedItems.ContainsKey(x.Key)))
                .ToArray();
            return items;
        }

        protected override ReactListItem[] Handle(Request request)
        {
            return Get(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactListItem[]>
        {
            public Request(IEnumerable<Hold> selectedItems = null)
                : this(selectedItems is null ? new List<string>() : selectedItems.Select(x => x.Key).ToList())
            {
            }

            public Request(IList<string> selectedKeys)
            {
                SelectedKeys = selectedKeys;
            }

            public IList<string> SelectedKeys { get; }
        }
    }
}