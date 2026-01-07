using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasConfigurations : RequestHandler<GetEFileTexasConfigurations.Request, List<EFileTexasConfiguration>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasConfigurations(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<EFileTexasConfiguration> Get(EFilingConfigurationModel eFilingConfigurationModel)
        {
            var filingType = EFileTexasFilingType.GetFor(eFilingConfigurationModel.FilingType);
            var eFileTexasConfigurations = new List<EFileTexasConfiguration>();

            if (!_mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.CourtCode.Code, filingType, EFileTexasConfigurationType.Court)).Result)
            {
                return eFileTexasConfigurations;
            }

            _mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.FilerType.Code, filingType, EFileTexasConfigurationType.FilerType)).Wait();
            if (!_mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.CaseCategory.Code, filingType, EFileTexasConfigurationType.CaseCategory)).Result)
            {
                return eFileTexasConfigurations;
            }

            _mediator.Send(new AddEFileConfigurationCodeIfValid.Request(eFileTexasConfigurations, eFilingConfigurationModel.RemedyType.Code, filingType, EFileTexasConfigurationType.RemedyType)).Wait();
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