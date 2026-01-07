using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetCountyEFilingConfigurationModel : RequestHandler<GetCountyEFilingConfigurationModel.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCountyEFilingConfigurationModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel GetFor(int countyId)
        {
            var selectedEFileTexasCodes = new SelectedEFilingCodes
            {
                CountyId = countyId,
                FilingType = EFileTexasFilingType.Initial.Key
            };
            var eFileTexasConfiguration = _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFileTexasCodes, true)).Result;
            eFileTexasConfiguration.CountyId = countyId;
            eFileTexasConfiguration.StateCourtIds.Clear();

            return eFileTexasConfiguration;
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            return GetFor(request.CountyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
        {
            public Request(int countyId)
            {
                CountyId = countyId;
            }

            public int CountyId { get; }
        }
    }
}