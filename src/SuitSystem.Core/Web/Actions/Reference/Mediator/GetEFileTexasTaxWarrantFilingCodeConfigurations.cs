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
    public sealed class GetEFileTexasTaxWarrantFilingCodeConfigurations : RequestHandler<GetEFileTexasTaxWarrantFilingCodeConfigurations.Request, List<EFileTexasFilingCodeConfiguration>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasTaxWarrantFilingCodeConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<EFileTexasFilingCodeConfiguration> Get(EFilingConfigurationModel eFilingConfigurationModel)
        {
            if (eFilingConfigurationModel.TaxWarrantFilingType?.Codes is null)
            {
                return new List<EFileTexasFilingCodeConfiguration>();
            }

            var filingType = EFileTexasFilingType.GetFor(eFilingConfigurationModel.FilingType);
            var eFileTexasFilingCodeConfigurations = new List<EFileTexasFilingCodeConfiguration>();
            foreach (var filingCode in eFilingConfigurationModel.TaxWarrantFilingType.Codes.Where(IsValidCode))
            {
                var eFileTexasFilingCodeConfiguration = _mediator.Send(new GetFilingCode.Request(filingCode, filingType, EFileTexasConfigurationType.TaxWarrantCaseType)).Result;
                _mediator.Send(new PopulateEFileTexasFilingComponentCodesConfiguration.Request(eFilingConfigurationModel.CourtCode.Code.Key, eFileTexasFilingCodeConfiguration)).Wait();
                eFileTexasFilingCodeConfigurations.Add(eFileTexasFilingCodeConfiguration);
            }

            return eFileTexasFilingCodeConfigurations;
        }

        private static bool IsValidCode(CodeWithTypeModel codeModel)
        {
            return GetEFileTexasTaxWarrantPartyTypeConfigurations.IsValidCode(codeModel);
        }

        protected override List<EFileTexasFilingCodeConfiguration> Handle(Request request)
        {
            return Get(request.EFilingConfigurationModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EFileTexasFilingCodeConfiguration>>
        {
            public Request(EFilingConfigurationModel eFilingConfigurationModel)
            {
                EFilingConfigurationModel = eFilingConfigurationModel;
            }

            public EFilingConfigurationModel EFilingConfigurationModel { get; }
        }
    }
}