using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class LookupEFileTexasServiceContacts : RequestHandler<LookupEFileTexasServiceContacts.Request, Tuple<IList<IServiceContact>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly CacheService _cacheService;
        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;
        private readonly string _serviceUserEmail;
        private readonly string _serviceUserPassword;

        [System.Diagnostics.DebuggerStepThrough]
        public LookupEFileTexasServiceContacts(
            IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider,
            IMediator mediator,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;

            _serviceUserEmail = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
            _serviceUserPassword = mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);

            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
            _cacheService = mediator.GetCacheService();
        }

        private Tuple<IList<IServiceContact>, Notification> Lookup(string firstName, string lastName, string email, string firmName, EFilingApi efilingApi)
        {

            return _cacheService.GetOrUpdate(GetServiceContactCacheFileName(firstName, lastName, email, firmName) + efilingApi.SourceSuffix,
                () =>
                {
                    var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(_serviceUserEmail, _serviceUserPassword, "looking up Service Contacts ", efilingApi);
                    if (!authenticateUserResponse.Item2.IsValid)
                    {
                        return new Tuple<IList<IServiceContact>, Notification>(new List<IServiceContact>(), authenticateUserResponse.Item2);
                    }

                    ServiceContactListResponse response;
                    var contactListRequest = new ServiceContactListRequest
                    {
                        FirmName = firmName,
                        FirstName = firstName,
                        LastName = lastName,
                        Email = email,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
                    };
                    try
                    {
                        response = efilingApi == EFilingApi.EFileTexas 
                            ? _efmClient.LookupServiceContacts(contactListRequest)
                            : _usLegalProClient.LookupServiceContacts(contactListRequest);
                    }
                    catch (Exception exception)
                    {
                        var reportException = ReportException("lookup service contact " + firmName.ToNonNull() + " " + lastName.ToNonNull() + (firmName is null ? "" : " at firm " + firmName) + (email is null ? "" : " with email " + email), exception, efilingApi);
                        return new Tuple<IList<IServiceContact>, Notification>(new List<IServiceContact>(), reportException);
                    }

                    var notification = _mediator.Send(new HandleServiceContactLookupResponse.Request(response, firstName.ToNonNull() + " " + lastName.ToNonNull() + (firmName is null ? "" : " at firm " + firmName) + (email is null ? "" : " with email " + email))).Result;
                    if (!notification.Item2.IsValid)
                    {
                        return new Tuple<IList<IServiceContact>, Notification>(new List<IServiceContact>(), notification.Item2);
                    }

                    var serviceContacts = (response.ServiceContacts ?? Array.Empty<ServiceContact>())
                        .GroupBy(x => x.ServiceContactID)
                        .Select(x => x.OrderByDescending(y => (y.FirmName ?? "").Length).First())
                        .ToArray();

                    return new Tuple<IList<IServiceContact>, Notification>(serviceContacts, Notification.Empty);
                },
                (filePath, item) =>
                {
                    if (!item.Item2.IsValid)
                    {
                        if (item.ToString().Contains("Exception"))
                        {
                            return;
                        }

                        SaveErrorMessages(item.Item2, filePath);
                        _mediator.WriteFile(filePath, "error");
                        return;
                    }

                    if (!(item.Item1 is null))
                    {
                        JsonReaderWriter.SerializeToFile(item.Item1, filePath);
                    }
                    else
                    {
                        _mediator.WriteFile(filePath, "null");
                    }
                },
                filePath =>
                {
                    if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
                    {
                        var messages = LoadErrorMessages<IList<IServiceContact>>(filePath);
                        return new Tuple<IList<IServiceContact>, Notification>(messages.Item, messages);
                    }

                    IList<IServiceContact> result;
                    try
                    {
                        var jsonReaderWriter = new JsonReaderWriter 
                        { 
                            UseTypePropertyToMapConcreteObjects = false,
                            UsePrivateSetters = true
                        };
                        result = jsonReaderWriter.DeserializeFromFile<IList<ServiceContact>>(filePath).Cast<IServiceContact>().ToList();
                    }
                    catch
                    {
                        result = null;
                        _mediator.DeleteFile(filePath);
                    }

                    return new Tuple<IList<IServiceContact>, Notification>(result, Notification.Empty);
                },
                true
            );
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception, EFilingApi efilingApi)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with " +efilingApi.Description+".  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        public static void SaveErrorMessages([NotNull] NotificationBase item, [NotNull] string filePath)
        {
            JsonReaderWriter.SerializeToFile(item.Messages.Select(x => new KeyValuePair<string, NotificationSeverity>(x.Message, x.Severity)).ToArray(), filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix);
        }

        [NotNull]
        public static Notification<T> LoadErrorMessages<T>([NotNull] string filePath)
        {
            var messages = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true }.DeserializeFromFile<KeyValuePair<string, NotificationSeverity>[]>(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix)
                .Select(x => new NotificationMessage(x.Value, x.Key));
            var notification = new Notification<T>();
            foreach (var message in messages)
            {
                notification.Add(message);
            }

            return notification;
        }

        public static string GetServiceContactCacheFileName([CanBeNull] string firstName, [CanBeNull] string lastName, [CanBeNull] string email, [CanBeNull] string firmName)
        {
            return "lookupServiceContacts_" + (firmName is null ? "" : GetValidFileName.CleanFileName(firmName).ToLower())
                                            + "." + (firstName is null ? "" : GetValidFileName.CleanFileName(firstName).ToLower())
                                            + "." + (lastName is null ? "" : GetValidFileName.CleanFileName(lastName).ToLower())
                                            + "." + (email is null ? "" : GetValidFileName.CleanFileName(email).ToLower())
                                            + ".json";
        }

        protected override Tuple<IList<IServiceContact>, Notification> Handle(Request request)
        {
            var efilingApi = _mediator.GetEFilingApi();
            var notification = Lookup(request.FirstName, request.LastName, request.Email, request.FirmName, efilingApi);
            if (!notification.Item2.IsValid)
            {
                // try the other api, note use of != 
                notification = efilingApi != EFilingApi.EFileTexas
                    ? Lookup(request.FirstName, request.LastName, request.Email, request.FirmName, EFilingApi.EFileTexas)
                    : Lookup(request.FirstName, request.LastName, request.Email, request.FirmName, EFilingApi.USLegalPro);
            }
            return notification;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<IServiceContact>, Notification>>
        {
            public Request(string firstName, string lastName, string email, string firmName)
            {
                FirstName = firstName;
                LastName = lastName;
                Email = email;
                FirmName = firmName;
            }

            public string FirstName { get; }
            public string LastName { get; }
            public string Email { get; }
            public string FirmName { get; }
        }
    }
}