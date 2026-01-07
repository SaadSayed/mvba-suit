using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetStateCourtEFilingConfigurationModel : RequestHandler<GetStateCourtEFilingConfigurationModel.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStateCourtEFilingConfigurationModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel Get(int? stateCourtId, int countyId)
        {
            var selectedEFileTexasCodes = new SelectedEFilingCodes
            {
                CountyId = countyId,
                StateCourtId = stateCourtId,
                FilingType = EFileTexasFilingType.Subsequent.Key,
                IsSubsequentCourtConfigurationPage = !(stateCourtId is null)
            };
            var eFileTexasConfiguration = _mediator.Send(new PopulateEFileTexasConfiguration.Request(selectedEFileTexasCodes, true)).Result;
            eFileTexasConfiguration.CountyId = countyId;
            eFileTexasConfiguration.StateCourtId = stateCourtId;
            eFileTexasConfiguration.StateCourtIds.Clear();
            if (stateCourtId.HasValue)
            {
                eFileTexasConfiguration.StateCourtIds.Add(stateCourtId.Value);
            }

            return eFileTexasConfiguration;
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            return Get(request.StateCourtId, request.CountyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
        {
            public Request(int? stateCourtId, int countyId)
            {
                StateCourtId = stateCourtId;
                CountyId = countyId;
            }

            public int? StateCourtId { get; }
            public int CountyId { get; }
        }
    }
}