using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCaseTypeConfigurations : RequestHandler<GetEFileTexasCaseTypeConfigurations.Request, List<EFileTexasConfiguration>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseTypeConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<EFileTexasConfiguration> Get(EFilingConfigurationModel eFilingConfigurationModel)
        {
            var filingType = EFileTexasFilingType.GetFor(eFilingConfigurationModel.FilingType);
            var eFileTexasConfigurations = new List<EFileTexasConfiguration>();

            _mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.CaseTypes.SuitCode.Code, filingType, EFileTexasConfigurationType.SuitCaseType)).Wait();
            _mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.CaseTypes.TaxWarrantCode.Code, filingType, EFileTexasConfigurationType.TaxWarrantCaseType)).Wait();

            return eFileTexasConfigurations;
        }

        protected override List<EFileTexasConfiguration> Handle(Request request)
        {
            return Get(request.EFilingConfigurationModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<EFileTexasConfiguration>>
        {
            public Request(EFilingConfigurationModel eFilingConfigurationModel)
            {
                EFilingConfigurationModel = eFilingConfigurationModel;
            }

            public EFilingConfigurationModel EFilingConfigurationModel { get; }
        }
    }
}