using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountTypeReactListItemArray : RequestHandler<GetPropertyAccountTypeReactListItemArray.Request, ReactListItem[]>
    {
        private static ReactListItem GetItem(PropertyAccountType x, bool selected)
        {
            if (x is null)
            {
                return new ReactListItem();
            }

            return new ReactListItem(x.Key, x.Description, selected);
        }

        [NotNull]
        public static IEnumerable<PropertyAccountType> TryGetSelected(IList<string> selectedKeys)
        {
            if (selectedKeys is null)
            {
                return new List<PropertyAccountType>();
            }

            var lookup = PropertyAccountType.GetAll().ToDictionary(x => x.Key);
            var list = selectedKeys.Where(x => lookup.ContainsKey(x)).Select(x => lookup[x]).ToList();
            return list;
        }

        protected override ReactListItem[] Handle(Request request)
        {
            return Get(request.Selected);
        }

        private static ReactListItem[] Get(IList<string> selected)
        {
            var selectedLookup = selected.ToHashSet();
            var values = PropertyAccountType.GetAll()
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x=>GetItem(x, selectedLookup.Contains(x.Key)))
                .ToArray();
            return values;
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactListItem[]>
        {
            public IList<string> Selected { get; }

            public Request(IList<string> selected)
            {
                Selected = selected;
            }
        }
    }
}