using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public class ServiceBaseUrlSource : IBaseUrlSource
    {
        private readonly IMediator _mediator;
        private string _cacheBaseDir;
        private string _serviceBaseUrl;

        [System.Diagnostics.DebuggerStepThrough]
        public ServiceBaseUrlSource(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public string ServiceBaseUrl => _serviceBaseUrl ?? (_serviceBaseUrl = _mediator.GetApplicationConfigurationSetting(ConfigFileBaseUrlSource.ServiceBaseUrlConfigKey));
        public string CacheBaseDir => _cacheBaseDir ?? (_cacheBaseDir = _mediator.Send(new GetTempPath.Request()).Result);
    }
}