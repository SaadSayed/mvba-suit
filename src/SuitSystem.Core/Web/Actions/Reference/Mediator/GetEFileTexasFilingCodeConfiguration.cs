using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingCodeConfiguration : RequestHandler<GetEFileTexasFilingCodeConfiguration.Request, EFileTexasFilingCodeConfiguration>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingCodeConfiguration(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private EFileTexasFilingCodeConfiguration Get(string filingTypeCode, CodeWithTypeModel filingCodeConfiguration, string courtCode, EFileTexasConfigurationType eFileTexasConfigurationType)
        {
            var filingType = EFileTexasFilingType.GetFor(filingTypeCode);
            if (!IsValidCode(filingCodeConfiguration))
            {
                return null;
            }

            var eFileTexasFilingCodeConfiguration = _mediator.Send(new GetFilingCode.Request(filingCodeConfiguration, filingType, eFileTexasConfigurationType)).Result;
            if (eFileTexasFilingCodeConfiguration is null)
            {
                return null;
            }

            _mediator.Send(new PopulateEFileTexasFilingComponentCodesConfiguration.Request(courtCode, eFileTexasFilingCodeConfiguration)).Wait();
            return eFileTexasFilingCodeConfiguration;
        }

        private static bool IsValidCode(CodeWithTypeModel codeModel)
        {
            return GetEFileTexasTaxWarrantPartyTypeConfigurations.IsValidCode(codeModel);
        }

        protected override EFileTexasFilingCodeConfiguration Handle(Request request)
        {
            return Get(request.FilingType, request.FilingCodeConfiguration, request.CourtCode, request.EFileTexasConfigurationType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasFilingCodeConfiguration>
        {
            public Request(string filingType, CodeWithTypeModel filingCodeConfiguration, string courtCode, EFileTexasConfigurationType eFileTexasConfigurationType)
            {
                FilingType = filingType;
                FilingCodeConfiguration = filingCodeConfiguration;
                CourtCode = courtCode;
                EFileTexasConfigurationType = eFileTexasConfigurationType;
            }

            public string FilingType { get; }
            public CodeWithTypeModel FilingCodeConfiguration { get; }
            public string CourtCode { get; }
            public EFileTexasConfigurationType EFileTexasConfigurationType { get; }
        }
    }
}