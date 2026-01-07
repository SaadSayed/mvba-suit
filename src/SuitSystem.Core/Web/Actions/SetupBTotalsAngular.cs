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
    public sealed class SetupBTotalsAngular : RequestHandler<SetupBTotalsAngular.Request, BTotalsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBTotalsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override BTotalsModel Handle(Request request)
        {
            var model = new BTotalsModel
            {
                Jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList(),
                Subjurisdictions = new MultiSelectModel(),
                PropertyAccountTypes = _mediator.Send(new GetPropertyAccountTypesDropDownList.Request()).Result.Values.ToKeyValue(true).ToList()
            };
            return model;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BTotalsModel>
        {
        }
    }
}