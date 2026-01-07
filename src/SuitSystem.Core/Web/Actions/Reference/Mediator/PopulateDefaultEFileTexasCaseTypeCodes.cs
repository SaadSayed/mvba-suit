using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateDefaultEFileTexasCaseTypeCodes : RequestHandler<PopulateDefaultEFileTexasCaseTypeCodes.Request>
    {
        private static void Populate(EFilingConfigurationModel eFilingConfiguration, EFilingConfigurationModel defaultConfiguration)
        {
            var suitCaseType = eFilingConfiguration.CaseTypes.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CaseTypes.SuitCode.Code.Value);
            if (!(suitCaseType is null))
            {
                eFilingConfiguration.CaseTypes.SuitCode.Code.Key = suitCaseType.Key;
                eFilingConfiguration.CaseTypes.SuitCode.Code.Value = suitCaseType.Value;
            }

            var taxWarrantCaseType = eFilingConfiguration.CaseTypes.Values.FirstOrDefault(x => x.Value == defaultConfiguration.CaseTypes.TaxWarrantCode.Code.Value);
            if (!(taxWarrantCaseType is null))
            {
                eFilingConfiguration.CaseTypes.TaxWarrantCode.Code.Key = taxWarrantCaseType.Key;
                eFilingConfiguration.CaseTypes.TaxWarrantCode.Code.Value = taxWarrantCaseType.Value;
            }
        }

        protected override void Handle(Request request)
        {
            Populate(request.EFilingConfiguration, request.DefaultConfiguration);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFilingConfigurationModel eFilingConfiguration, EFilingConfigurationModel defaultConfiguration)
            {
                EFilingConfiguration = eFilingConfiguration;
                DefaultConfiguration = defaultConfiguration;
            }

            public EFilingConfigurationModel EFilingConfiguration { get; }
            public EFilingConfigurationModel DefaultConfiguration { get; }
        }
    }
}