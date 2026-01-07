using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupTrendsReportAngular : RequestHandler<SetupTrendsReportAngular.Request, TrendsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupTrendsReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TrendsModel Create()
        {
            var model = new TrendsModel
            {
                Jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList(),
            };
            return model;
        }

        protected override TrendsModel Handle(Request request)
        {
            return Create();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TrendsModel>
        {
        }
    }
}