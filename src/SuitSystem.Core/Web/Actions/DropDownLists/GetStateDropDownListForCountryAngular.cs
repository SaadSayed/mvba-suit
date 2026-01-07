using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetStateDropDownListForCountryAngular : RequestHandler<GetStateDropDownListForCountryAngular.Request, DropDownListModel<DropDownListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStateDropDownListForCountryAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DropDownListModel<DropDownListItemModel> Get(string countryKey, string stateKey)
        {
            var country = Country.GetFor(countryKey).OrDefault();
            return new DropDownListModel<DropDownListItemModel>
            {
                SelectedValue = stateKey is null ? null : GetItem(State.GetFor(stateKey)),
                Values = _mediator.GetStatesForCountriesOrderedByDisplayOrderNumber(country)
                    .Select(GetItem)
                    .ToList()
            };
        }

        public static DropDownListItemModel GetItem(State state)
        {
            return new DropDownListItemModel(State.GetNonNullKey(state), State.GetNonNullDescription(state));
        }

        protected override DropDownListModel<DropDownListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DropDownListModel<DropDownListItemModel>
                {
                    Alert = alert
                };
            }
            return Get(request.CountryKey, request.StateKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel<DropDownListItemModel>>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Country))]
            public string CountryKey { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(State))]
            public string StateKey { get; set; }
        }
    }
}