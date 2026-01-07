using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasDefaultSettings : RequestHandler<GetEFileTexasDefaultSettings.Request, SelectedEFilingCodes>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasDefaultSettings(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SelectedEFilingCodes Get()
        {
            var eFileTexasSettings = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
            var selectedEFileTexasCodes = new SelectedEFilingCodes
            {
                CompareNameOnly = true
            };
            if (eFileTexasSettings.CountyConfiguration)
            {
                selectedEFileTexasCodes.CountyId = eFileTexasSettings.CountyId;
                selectedEFileTexasCodes.FilingType = EFileTexasFilingType.Initial.Key;
            }
            else
            {
                selectedEFileTexasCodes.StateCourtId = eFileTexasSettings.StateCourtId == 0 ? (int?)null : eFileTexasSettings.StateCourtId;
                selectedEFileTexasCodes.CountyId = eFileTexasSettings.CountyId;
                selectedEFileTexasCodes.FilingType = EFileTexasFilingType.Subsequent.Key;
            }

            return selectedEFileTexasCodes;
        }

        protected override SelectedEFilingCodes Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SelectedEFilingCodes>
        {
        }
    }
}