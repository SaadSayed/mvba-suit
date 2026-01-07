using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas;
using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasPaymentAccounts : RequestHandler<GetEFileTexasPaymentAccounts.Request, Tuple<IList<PaymentAccount>, Notification>>
    {
        private readonly CacheService _cacheService;
        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;
        private readonly string _serviceUserEmail;
        private readonly string _serviceUserPassword;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasPaymentAccounts(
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

        private Tuple<IList<PaymentAccount>, Notification> Get()
        {
            var efilingApi = _mediator.GetEFilingApi();
            return _cacheService.GetOrUpdate("PaymentAccounts" + efilingApi.SourceSuffix,
                () =>
                {
                    var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(_serviceUserEmail, _serviceUserPassword, "fetching payment accounts", efilingApi);
                    if (!authenticateUserResponse.Item2.IsValid)
                    {
                        return new Tuple<IList<PaymentAccount>, Notification>(new List<PaymentAccount>(), authenticateUserResponse.Item2);
                    }

                    var paymentAccountListRequest = new PaymentAccountListRequest
                    {
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
                    };
                    var accounts = efilingApi == EFilingApi.EFileTexas 
                        ? _efmClient.GetPaymentAccountList(paymentAccountListRequest)
                        : _usLegalProClient.GetPaymentAccountList(paymentAccountListRequest);
                    return new Tuple<IList<PaymentAccount>, Notification>(accounts.PaymentAccounts ?? Array.Empty<PaymentAccount>(), Notification.Empty);
                },
                (filePath, item) =>
                {
                    if (!item.Item2.IsValid)
                    {
                        if (item.ToString().Contains("Exception"))
                        {
                            return;
                        }

                        LookupEFileTexasServiceContacts.SaveErrorMessages(item.Item2, filePath);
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
                        var messages = LookupEFileTexasServiceContacts.LoadErrorMessages<IList<PaymentAccount>>(filePath);
                        return new Tuple<IList<PaymentAccount>, Notification>(messages.Item, messages);
                    }

                    IList<PaymentAccount> result;
                    try
                    {
                        result = new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true, UsePrivateSetters = true }.DeserializeFromFile<IList<PaymentAccount>>(filePath);
                    }
#pragma warning disable CS0168 // Variable is declared but never used
                    catch (Exception exception)
#pragma warning restore CS0168 // Variable is declared but never used
                    {
                        result = null;
                        _mediator.DeleteFile(filePath);
                    }

                    return new Tuple<IList<PaymentAccount>, Notification>(result, Notification.Empty);
                },
                true);
        }

        protected override Tuple<IList<PaymentAccount>, Notification> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<PaymentAccount>, Notification>>
        {
        }
    }
}