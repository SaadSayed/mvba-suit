using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountTypesReactListItemList : RequestHandler<GetPropertyAccountTypesReactListItemList.Request, ReactListItem[]>
    {
        [NotNull]
        public static IEnumerable<PropertyAccountType> TryGetSelectedPropertyAccountTypes(ReactListItem[] items)
        {
            if (items is null)
            {
                return new List<PropertyAccountType>();
            }
            var selectedValues = items.Where(x=>x.IsSelected).ToList();
            if (!selectedValues.Any())
            {
                return new List<PropertyAccountType>();
            }

            var keys = selectedValues.Select(x => x.Id).ToList();
            return keys.Select(PropertyAccountType.GetFor).ToList();
        }

        private static ReactListItem GetItem(PropertyAccountType propertyAccountType, IReadOnlyDictionary<string, PropertyAccountType> selectedItems)
        {
            return new ReactListItem
            {
                Id = propertyAccountType.Key,
                Label = propertyAccountType.Description,
                IsSelected = selectedItems.ContainsKey(propertyAccountType.Key)
            };
        }

        protected override ReactListItem[] Handle(Request request)
        {
            var selectedItems = request.SelectedItems.ToDictionary(x => x.Key);
            var items = PropertyAccountType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x=>GetItem(x, selectedItems))
                .ToArray();
            return items;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactListItem[]>
        {
            public Request(IEnumerable<PropertyAccountType> selectedItems = null)
            {
                SelectedItems = selectedItems is null ? new List<PropertyAccountType>() : selectedItems.ToList();
            }

            public IList<PropertyAccountType> SelectedItems { get; }
        }
    }
}