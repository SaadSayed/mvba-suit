using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasSuitPartyTypeConfigurations : RequestHandler<GetEFileTexasSuitPartyTypeConfigurations.Request, List<EFileTexasPartyTypeConfiguration>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasSuitPartyTypeConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<EFileTexasPartyTypeConfiguration> Get(EFilingConfigurationModel eFilingConfigurationModel)
        {
            if (eFilingConfigurationModel.SuitPartyType?.Codes is null)
            {
                return new List<EFileTexasPartyTypeConfiguration>();
            }

            var filingType = EFileTexasFilingType.GetFor(eFilingConfigurationModel.FilingType);
            var list = eFilingConfigurationModel.SuitPartyType.Codes
                .Where(IsValidCode)
                .Select(partyType => _mediator.Send(new GetPartyTypeCode.Request(partyType, filingType, EFileTexasConfigurationType.SuitCaseType)).Result)
                .ToList();
            return list;
        }

        private static bool IsValidCode(CodeWithTypeModel codeModel)
        {
            return GetEFileTexasTaxWarrantPartyTypeConfigurations.IsValidCode(codeModel);
        }

        protected override List<EFileTexasPartyTypeConfiguration> Handle(Request request)
        {
            return Get(request.EFilingConfigurationModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EFileTexasPartyTypeConfiguration>>
        {
            public Request(EFilingConfigurationModel eFilingConfigurationModel)
            {
                EFilingConfigurationModel = eFilingConfigurationModel;
            }

            public EFilingConfigurationModel EFilingConfigurationModel { get; }
        }
    }
}