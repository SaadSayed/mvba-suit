using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetStateListForCountryListModel : RequestHandler<GetStateListForCountryListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStateListForCountryListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel Get(string countryKey)
        {
            var dropDownListModel = _mediator.Send(new GetStateDropDownListForCountryAngular.Request { CountryKey = countryKey }).Result;
            return new ListModel(dropDownListModel);
        }

        protected override ListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel
                {
                    Alert = alert
                };
            }
            return Get(request.CountryKey);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Country))]
            public string CountryKey { get; set; }
        }
    }
}