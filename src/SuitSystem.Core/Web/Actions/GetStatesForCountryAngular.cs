using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetStatesForCountryAngular : RequestHandler<GetStatesForCountryAngular.Request, KeyValueList>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStatesForCountryAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private KeyValueList Get(string countryKey)
        {
            var country = Country.GetFor(countryKey).OrDefault();
            var states = _mediator.GetStatesForCountriesOrderedByDisplayOrderNumber(country)
                .Select(GetStateDropDownListForCountryAngular.GetItem)
                .ToKeyValue()
                .ToArray();
            return new KeyValueList
            {
                Items = states
            };
        }

        protected override KeyValueList Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new KeyValueList
                {
                    Alert = alert
                };
            }
            return Get(request.CountryKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<KeyValueList>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Country))]
            public string CountryKey { get; set; }
        }
    }
}