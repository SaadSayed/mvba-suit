using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class SetEFilingConfig : RequestHandler<SetEFilingConfig.Request>
    {
        private static void Set(EFilingConfigurationModel eFilingConfig, SelectedEFilingCodes selectedEFilingCodes)
        {
            eFilingConfig.CountyId = selectedEFilingCodes.CountyId;
            eFilingConfig.StateCourtIds = selectedEFilingCodes.StateCourtIds;
            eFilingConfig.ConfigureCourts = selectedEFilingCodes.ConfigureCourts;
        }

        protected override void Handle(Request request)
        {
            Set(request.ConfigurationModel, request.Codes);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(EFilingConfigurationModel configurationModel, SelectedEFilingCodes codes)
            {
                ConfigurationModel = configurationModel;
                Codes = codes;
            }

            public EFilingConfigurationModel ConfigurationModel { get; }
            public SelectedEFilingCodes Codes { get; }
        }
    }
}