using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;
using MvbaCore.Services;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Utilities.Json;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class LoadEmailSettings : RequestHandler<LoadEmailSettings.Request, Tuple<LoadEmailSettings.EmailSettings[], Notification>>
    {
        private readonly IEmailSettingsProvider[] _emailSettingsProviders;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadEmailSettings(
            IEnumerable<IEmailSettingsProvider> emailSettingsProviders)
        {
            _emailSettingsProviders = emailSettingsProviders.ToArray();
        }

        private Tuple<EmailSettings[], Notification> Load()
        {
            var providers = _emailSettingsProviders
                .OrderBy(x => x.Order)
                .Where(x => x.IsMatch())
                .ToArray();
            if (!providers.Any())
            {
                return new Tuple<EmailSettings[], Notification>(null, Notification.ErrorFor("Unable to find a source from which to load email settings."));
            }

            var potentialSettings = providers.Select(x => x.GetSettings()).ToArray();
            if (!potentialSettings.Any(x => x.Item2.IsValid))
            {
                return new Tuple<EmailSettings[], Notification>(null, Notification.ErrorFor("None of the providers is able to load email settings."));
            }

            var settings = potentialSettings
                .Where(x => x.Item2.IsValid)
                .Select(x => x.Item1)
                .ToArray();
            return new Tuple<EmailSettings[], Notification>(settings, Notification.Empty);
        }

        protected override Tuple<EmailSettings[], Notification> Handle(Request request)
        {
            return Load();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<EmailSettings[], Notification>>
        {
        }

        public class EmailSettings
        {
#pragma warning disable 0649
            // ReSharper disable InconsistentNaming
            public string from;
            public string to;
            public bool useSsl;
            public int smtpPort;
            public string userName;
            public string password;
            public string smtpServer;
            // ReSharper restore InconsistentNaming
#pragma warning restore 0649
        }
    }

    public interface IEmailSettingsProvider
    {
        int Order { get; }
        Tuple<LoadEmailSettings.EmailSettings, Notification> GetSettings();
        bool IsMatch();
    }

    [UsedImplicitly]
    public class Log4NetEmailSettingsProvider : IEmailSettingsProvider
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public Log4NetEmailSettingsProvider(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch()
        {
            var config = GetAppenderConfig();
            return config.Any();
        }

        public int Order => 10;

        public Tuple<LoadEmailSettings.EmailSettings, Notification> GetSettings()
        {
            var lines = GetAppenderConfig();
            var to = lines.FirstOrDefault(x => x.Contains("<to value="));
            if (to is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <to value=''> element is missing from the config file"));
            }

            var from = lines.FirstOrDefault(x => x.Contains("<from value="));
            if (from is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <from value=''> element is missing from the config file"));
            }

            var host = lines.FirstOrDefault(x => x.Contains("<smtpHost value="));
            if (host is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <smtpHost value=''> element is missing from the config file"));
            }

            var smtpPort = lines.FirstOrDefault(x => x.Contains("<port value="));
            if (smtpPort is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <port value=''> element is missing from the config file"));
            }

            if (!int.TryParse(GetQuotedValue(smtpPort), out var smtpPortInt))
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <port value=''> in the config file must be an integer value."));
            }

            var userName = lines.FirstOrDefault(x => x.Contains("<username value="));
            if (userName is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <username value=''> element is missing from the config file"));
            }

            var password = lines.FirstOrDefault(x => x.Contains("<password value="));
            if (password is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <password value=''> element is missing from the config file"));
            }

            var enableSsl = lines.FirstOrDefault(x => x.Contains("<EnableSsl value="));
            if (enableSsl is null)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <EnableSsl value=''> element is missing from the config file"));
            }

            if (!bool.TryParse(GetQuotedValue(enableSsl), out var enableSslBool))
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Email <EnableSsl value=''> in the config file must be a boolean value"));
            }

            var settings = new LoadEmailSettings.EmailSettings
            {
                to = GetQuotedValue(to),
                from = GetQuotedValue(from),
                password = GetQuotedValue(password),
                smtpPort = smtpPortInt,
                smtpServer = GetQuotedValue(host),
                userName = GetQuotedValue(userName),
                useSsl = enableSslBool
            };
            return new Tuple<LoadEmailSettings.EmailSettings, Notification>(settings, Notification.Empty);
        }

        private IList<string> GetAppenderConfig()
        {
            var configFilePath = GetConfigFilePath();
            if (!_mediator.FileExists(configFilePath))
            {
                // running in service or unit test
                return Array.Empty<string>();
            }

            var lines = _mediator.Send(new ReadLinesFromFile.Request(configFilePath)).Result
                .SkipWhile(x => !x.Contains("SmtpAppender"))
                .TakeWhile(x => !x.Contains("</layout>"))
                .ToList();
            return lines;
        }

        private static string GetConfigFilePath()
        {
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (!(AppDomain.CurrentDomain is null)) // Only available in .NET Framework
            {
                return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            }
            return "appsettings.json"; // .NET Core/Standard
        }

        private static string GetQuotedValue(string source)
        {
            var startIndex = source.IndexOf('"') + 1;
            var endIndex = source.LastIndexOf('"');
            var value = source.Substring(startIndex, endIndex - startIndex);
            return value;
        }
    }

    [UsedImplicitly]
    public class ElmahEmailSettingsProvider : IEmailSettingsProvider
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ElmahEmailSettingsProvider(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        public Tuple<LoadEmailSettings.EmailSettings, Notification> GetSettings()
        {
            var json = ConvertXmlToJson(GetElmahConfig());

            try
            {
                var settings = JsonReaderWriter.DeserializeFromJsonString<LoadEmailSettings.EmailSettings>(json);
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(settings, Notification.Empty);
            }
            catch (Exception ex)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor("Caught exception reading Elmah email info - " + ex.Message));
            }
        }

        public bool IsMatch()
        {
            var elmahConfig = GetElmahConfig();
            return !(elmahConfig is null);
        }

        public int Order => 20;

        public static string ConvertXmlToJson(string xml)
        {
            var step1 = xml.Replace("<errorMail", "<errorMail\"");
            var step2 = step1.Replace("\" ", "\", \"");
            var step3 = step2.Replace("<errorMail\",", "{");
            var step4 = step3.Replace(", \"/>", "}");
            var step5 = step4.Replace("=\"", "\":\"");
            return step5;
        }

        [CanBeNull]
        private string GetElmahConfig()
        {
            var applicationDirectory = _fileSystemService.GetCurrentWebApplicationPath();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (applicationDirectory is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return null;
            }
            // ReSharper restore HeuristicUnreachableCode

            var webConfigFilePath = Path.Combine(applicationDirectory, "web.config");
            if (!_mediator.FileExists(webConfigFilePath))
            {
                // running in service or unit test
                return null;
            }

            var elmahEmailSetting = _mediator.Send(new ReadLinesFromFile.Request(webConfigFilePath)).Result
                .FirstOrDefault(x => x.TrimStart().StartsWith("<errorMail"));
            return elmahEmailSetting;
        }
    }

    [UsedImplicitly]
    public class EmailFromAppConfigSettingsProvider : IEmailSettingsProvider
    {
        private readonly IApplicationConfigurationSettingProvider _applicationConfigurationSettingProvider;

        [System.Diagnostics.DebuggerStepThrough]
        public EmailFromAppConfigSettingsProvider(
            IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider)
        {
            _applicationConfigurationSettingProvider = applicationConfigurationSettingProvider;
        }

        public Tuple<LoadEmailSettings.EmailSettings, Notification> GetSettings()
        {
            try
            {
                var smtpPort = _applicationConfigurationSettingProvider.GetSetting("email_smtp_port");
                var settings = new LoadEmailSettings.EmailSettings
                {
                    to = _applicationConfigurationSettingProvider.GetSetting("email_to"),
                    from = _applicationConfigurationSettingProvider.GetSetting("email_from"),
                    password = _applicationConfigurationSettingProvider.GetSetting("email_password"),
                    smtpPort = int.Parse(smtpPort),
                    smtpServer = _applicationConfigurationSettingProvider.GetSetting("email_smtp_server"),
                    userName = _applicationConfigurationSettingProvider.GetSetting("email_username"),
                    useSsl = _applicationConfigurationSettingProvider.GetSettingAsBool("email_use_ssl")
                };
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(settings, Notification.Empty);
            }
            catch (Exception exception)
            {
                return new Tuple<LoadEmailSettings.EmailSettings, Notification>(null, Notification.ErrorFor(exception.Message));
            }
        }

        public bool IsMatch()
        {
            var settings = GetSettings();
            return settings.Item2.IsValid &&
                   !settings.Item1.to.IsNullOrEmpty(true) &&
                   !settings.Item1.from.IsNullOrEmpty(true) &&
                   !settings.Item1.password.IsNullOrEmpty(true) &&
                   !settings.Item1.smtpServer.IsNullOrEmpty(true) &&
                   !settings.Item1.userName.IsNullOrEmpty(true) &&
                   settings.Item1.smtpPort != 0;
        }

        public int Order => 40;
    }
}