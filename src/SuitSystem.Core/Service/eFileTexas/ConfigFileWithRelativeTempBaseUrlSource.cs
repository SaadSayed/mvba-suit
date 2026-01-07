using System.Configuration;
using System.IO;

using MediatR;

using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Messaging;
using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas
{
    public class ConfigFileWithRelativeTempBaseUrlSource : IBaseUrlSource
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string ServiceBaseUrlConfigKey = "ServiceBaseUrl";
        private static string _serviceBaseUrl;
        private readonly IMediator _mediator;
        private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;
        private string _cacheBaseDir;

        [System.Diagnostics.DebuggerStepThrough]
        public ConfigFileWithRelativeTempBaseUrlSource(
            IMediator mediator,
            IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider)
        {
            _mediator = mediator;
            _applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
        }

        public string ServiceBaseUrl
        {
            get
            {
                if (_serviceBaseUrl is null)
                {
                    _serviceBaseUrl = _applicationConfigurationSettingProvider.GetSetting(ServiceBaseUrlConfigKey);
                    if (string.IsNullOrEmpty(_serviceBaseUrl))
                    {
                        throw new ConfigurationErrorsException("'" + ServiceBaseUrlConfigKey + "' must be defined in the App.Config or Web.Config. e.g.  https://efsptest.efiletexas.gov/efm/");
                    }
                }

                return _serviceBaseUrl;
            }
        }
        public string CacheBaseDir => _cacheBaseDir ?? (_cacheBaseDir = Path.GetDirectoryName(_mediator.Send(new GetEFileTexasCodeCachePath.Request()).Result));
    }
}