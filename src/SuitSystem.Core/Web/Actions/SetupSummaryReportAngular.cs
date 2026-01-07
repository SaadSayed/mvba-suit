using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupSummaryReportAngular : RequestHandler<SetupSummaryReportAngular.Request, SummaryReportRequestModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSummaryReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SummaryReportRequestModel GetSummaryReportRequestModel()
        {
            return new SummaryReportRequestModel
            {
                Jurisdiction = new MultiSelectModel
                {
                    Values = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().Select(x => GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.GetItem(x)).ToList()
                }
            };
        }

        protected override SummaryReportRequestModel Handle(Request request)
        {
            var requestModel = GetSummaryReportRequestModel();
            return requestModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SummaryReportRequestModel>
        {
        }
    }
}