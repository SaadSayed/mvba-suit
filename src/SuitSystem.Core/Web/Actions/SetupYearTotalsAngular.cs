using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupYearTotalsAngular : RequestHandler<SetupYearTotalsAngular.Request, YearTotalsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupYearTotalsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override YearTotalsModel Handle(Request request)
        {
            var model = new YearTotalsModel
            {
                Jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList(),
                Dataloads = new DropDownListModel(),
                Subjurisdictions = new MultiSelectModel(),
                PropertyAccountTypes = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result.Values.ToKeyValue(true).ToList()
            };
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<YearTotalsModel>
        {
        }
    }
}