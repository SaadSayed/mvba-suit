using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountTypesMultiSelect : RequestHandler<GetPropertyAccountTypesMultiSelect.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetPropertyAccountTypesMultiSelect(IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        public static IEnumerable<PropertyAccountType> TryGetSelectedPropertyAccountTypes(MultiSelectModel multiSelectModel)
        {
            var selectedValues = multiSelectModel?.SelectedValues;
            if (selectedValues is null)
            {
                return new List<PropertyAccountType>();
            }

            var keys = selectedValues.Select(x => x.Key).ToList();
            return keys.Select(PropertyAccountType.GetFor).ToList();
        }

        [NotNull]
        public static IEnumerable<PropertyAccountType> TryGetSelectedPropertyAccountTypes(MultiSelectRequestModelHavingSelectedValuesWithKey multiSelectModel)
        {
            var selectedValues = multiSelectModel?.SelectedValues;
            if (selectedValues is null)
            {
                return new List<PropertyAccountType>();
            }

            var keys = selectedValues.Select(x => x.Key).ToList();
            return keys.Select(PropertyAccountType.GetFor).ToList();
        }

        protected override MultiSelectModel Handle(Request request)
        {
            return new MultiSelectModel
            {
                Values = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result.Values.ToKeyValue().ToList(),
                SelectedValues = request.SelectedItems.Select(GetPropertyAccountTypesDropDownList.GetItem).ToKeyValue().ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            public Request(IEnumerable<PropertyAccountType> selectedItems = null)
            {
                SelectedItems = selectedItems is null ? new List<PropertyAccountType>() : selectedItems.ToList();
            }

            public IList<PropertyAccountType> SelectedItems { get; }
        }
    }
}