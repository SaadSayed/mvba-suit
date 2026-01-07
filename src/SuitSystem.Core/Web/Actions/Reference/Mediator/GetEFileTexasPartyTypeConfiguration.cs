using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasPartyTypeConfiguration : RequestHandler<GetEFileTexasPartyTypeConfiguration.Request, EFileTexasPartyTypeConfiguration>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasPartyTypeConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        public EFileTexasPartyTypeConfiguration Get(SelectedEFilingCodes selectedEFilingCodes, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            var filingType = EFileTexasFilingType.GetFor(selectedEFilingCodes.FilingType);
            if (!IsValidCode(selectedEFilingCodes.PartyConfiguration))
            {
                return null;
            }

            return _mediator.Send(new GetPartyTypeCode.Request(selectedEFilingCodes.PartyConfiguration, filingType, eFileTexasConfigurationType)).Result;
        }

        private static bool IsValidCode(CodeWithTypeModel codeModel)
        {
            return GetEFileTexasTaxWarrantPartyTypeConfigurations.IsValidCode(codeModel);
        }

        protected override EFileTexasPartyTypeConfiguration Handle(Request request)
        {
            return Get(request.SelectedEFilingCodes, request.EFileTexasConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasPartyTypeConfiguration>
        {
            public Request(SelectedEFilingCodes selectedEFilingCodes, EFileTexasConfigurationType eFileTexasConfigurationType)
            {
                SelectedEFilingCodes = selectedEFilingCodes;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
            }

            public SelectedEFilingCodes SelectedEFilingCodes { get; }
            public EFileTexasConfigurationType EFileTexasConfigurationType { get; }
        }
    }
}