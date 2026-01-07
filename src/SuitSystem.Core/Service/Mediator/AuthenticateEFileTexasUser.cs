using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class AuthenticateEFileTexasUser : RequestHandler<AuthenticateEFileTexasUser.Request, Tuple<IHaveUserCredentials, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AuthenticateEFileTexasUser(
            IEFileTexasCachedInfoCommon common,
            IMediator mediator,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _common = common;
            _mediator = mediator;
            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IHaveUserCredentials, Notification> Authenticate(User user, EFilingApi eFilingApi)
        {
            var userPassword = _mediator.Send(new DecodeUserPassword.Request(user, user.EFileTexasPassword)).Result;
            return Authenticate(user.EFileTexasEmail, userPassword, "authenticating user", eFilingApi);
        }

        private Tuple<IHaveUserCredentials, Notification> Authenticate(string userEmail, string userPassword, string actionAttempted, EFilingApi eFilingApi)
        {
            var sourceSuffix = eFilingApi.SourceSuffix;

            return _common.CacheService.GetOrUpdate(
                "user_" + (userEmail ?? "").Replace('@', '_') + sourceSuffix,
                () => Fetch(userEmail, userPassword, actionAttempted, eFilingApi),
                WriteToDisk,
                ReadFromDisk,
                true);
        }

        [NotNull]
        private static Notification HandleAuthenticationResponse([CanBeNull] string email, [NotNull] IHaveErrors response)
        {
            if (!(response.Errors is null) && response.Errors.Any() && response.Errors.Single().ErrorCode != "0")
            {
                var message = $"{email ?? ""} was not signed in because: {response.Errors.Single().ErrorText}";
                if (EnvironmentExtensions.IsProductionServer())
                {
                    efileErrorsLogger.Warn(message);
                }

                return Notification.ErrorFor(message);
            }

            return Notification.Empty;
        }

        private void WriteToDisk(string filePath, Tuple<IHaveUserCredentials, Notification> item)
        {
            if (!item.Item2.IsValid)
            {
                if (item.ToString().Contains("Exception"))
                {
                    return;
                }

                _common.SaveErrorMessages(item.Item2, filePath);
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
        }

        private Tuple<IHaveUserCredentials, Notification> Fetch(string userEmail, string userPassword, string actionAttempted, EFilingApi eFilingApi)
        {
            AuthenticateResponse authenticateUserResponse;
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    authenticateUserResponse = _efmClient.AuthenticateUser(userEmail, userPassword);
                }
                else
                {
                    var webRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result;
                    var authenticateRequest = new AuthenticateRequest(webRequestInfo)
                    {
                        UserName = userEmail,
                        Password = userPassword
                    };
                    authenticateUserResponse = _usLegalProClient.AuthenticateUser(authenticateRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message == "CallerNotAuthenticated")
                {
                    efileErrorsLogger.Error("Error authenticating user " + userEmail + ". Is our SSL certificate installed on eFiling? ");
                }

                return new Tuple<IHaveUserCredentials, Notification>(null, Notification.ErrorFor("Error " + actionAttempted + ": " + exception.Message));
            }

            // ReSharper disable once AssignNullToNotNullAttribute
            var notification = HandleAuthenticationResponse(userEmail, authenticateUserResponse);
            if (!notification.IsValid)
            {
                return new Tuple<IHaveUserCredentials, Notification>(null, Notification.ErrorFor("Error " + actionAttempted + ": " + notification));
            }

            return new Tuple<IHaveUserCredentials, Notification>(authenticateUserResponse, Notification.Empty);
        }

        private Tuple<IHaveUserCredentials, Notification> ReadFromDisk(string filePath)
        {
            if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
            {
                var notification = _common.LoadErrorMessages<IHaveUserCredentials>(filePath);
                return new Tuple<IHaveUserCredentials, Notification>(notification.Item, notification);
            }

            AuthenticateResponse result;
            try
            {
                var jsonReaderWriter = new JsonReaderWriter 
                { 
                    UseTypePropertyToMapConcreteObjects = true,
                    UsePrivateSetters = true
                };
                result = jsonReaderWriter.DeserializeFromFile<AuthenticateResponse>(filePath);
            }
            catch
            {
                result = null;
                _mediator.DeleteFile(filePath);
            }

            return new Tuple<IHaveUserCredentials, Notification>(result, Notification.Empty);
        }

        protected override Tuple<IHaveUserCredentials, Notification> Handle(Request request)
        {
            if (!(request.User is null))
            {
                return Authenticate(request.User, request.EFilingApi);
            }

            return Authenticate(request.UserEmail, request.UserPassword, request.ActionAttempted, request.EFilingApi);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IHaveUserCredentials, Notification>>
        {
            public Request(User user, EFilingApi eFilingApi)
            {
                User = user;
                EFilingApi = eFilingApi;
            }

            public Request([CanBeNull] string userEmail, [CanBeNull] string userPassword, [NotNull] string actionAttempted, EFilingApi eFilingApi)
            {
                UserEmail = userEmail;
                UserPassword = userPassword;
                ActionAttempted = actionAttempted;
                EFilingApi = eFilingApi;
            }

            public User User { get; }

            public string UserEmail { get; }
            public string UserPassword { get; }
            public string ActionAttempted { get; }
            public EFilingApi EFilingApi { get; }
        }
    }
}