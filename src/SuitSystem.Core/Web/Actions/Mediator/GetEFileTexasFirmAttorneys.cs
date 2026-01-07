using System;
using System.Collections.Generic;
using System.Linq;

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
    public sealed class GetEFileTexasFirmAttorneys : RequestHandler<GetEFileTexasFirmAttorneys.Request, Tuple<IList<EFileTexasAttorneyModel>, Notification>>
    {
        private readonly CacheService _cacheService;
        private readonly IEFMClient _efmClient; 
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;
        private readonly string _serviceUserEmail;
        private readonly string _serviceUserPassword;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFirmAttorneys(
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

        private Tuple<IList<EFileTexasAttorneyModel>, Notification> Get()
        {
            var firmAttorneys = GetFirmAttorneysInternal();
            if (!firmAttorneys.IsValid)
            {
                return new Tuple<IList<EFileTexasAttorneyModel>, Notification>(null, firmAttorneys);
            }

            var eFileTexasAttorneyModels = firmAttorneys.Item?.Select(GetEFileTexasAttorneyModel)
                .OrderBy(x => x.FirstName).ThenBy(x => x.LastName)
                .ToArray() ?? (IList<EFileTexasAttorneyModel>)new List<EFileTexasAttorneyModel>();
            return new Tuple<IList<EFileTexasAttorneyModel>, Notification>(eFileTexasAttorneyModels, Notification.Empty);
        }

        private static EFileTexasAttorneyModel GetEFileTexasAttorneyModel(Attorney x)
        {
            return new EFileTexasAttorneyModel
            {
                Id = x.Guid,
                FirstName = x.FirstName,
                MiddleName = x.MiddleName,
                LastName = x.LastName,
                BarNumber = x.BarNumber,
                FirmId = x.FirmID
            };
        }

        private Notification<IList<Attorney>> GetFirmAttorneysInternal()
        {
            var efilingApi = _mediator.GetEFilingApi();
            return _cacheService.GetOrUpdate("Attorneys" + efilingApi.SourceSuffix,
                () =>
                {
                    var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(_serviceUserEmail, _serviceUserPassword, "fetching firm attorneys", efilingApi);
                    if (!authenticateUserResponse.Item2.IsValid)
                    {
                        return new Notification<IList<Attorney>>(authenticateUserResponse.Item2);
                    }

                    var attorneyListRequest = new AttorneyListRequest
                    {
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result
                    };
                    var attorneys = efilingApi == EFilingApi.EFileTexas 
                        ? _efmClient.GetAttorneyList(attorneyListRequest)
                        : _usLegalProClient.GetAttorneyList(attorneyListRequest);
                    return new Notification<IList<Attorney>>
                    {
                        Item = attorneys.Attorneys
                    };
                },
                (filePath, item) =>
                {
                    if (!item.IsValid)
                    {
                        if (item.ToString().Contains("Exception"))
                        {
                            return;
                        }

                        LookupEFileTexasServiceContacts.SaveErrorMessages(item, filePath);
                        _mediator.WriteFile(filePath, "error");
                        return;
                    }

                    if (!(item.Item is null))
                    {
                        JsonReaderWriter.SerializeToFile(item.Item, filePath);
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
                        return LookupEFileTexasServiceContacts.LoadErrorMessages<IList<Attorney>>(filePath);
                    }

                    IList<Attorney> result;
                    try
                    {
                        var jsonReaderWriter = new JsonReaderWriter 
                        { 
                            UseTypePropertyToMapConcreteObjects = true,
                            UsePrivateSetters = true
                        };
                        result = jsonReaderWriter.DeserializeFromFile<IList<Attorney>>(filePath);
                    }
                    catch
                    {
                        result = null;
                        _mediator.DeleteFile(filePath);
                    }

                    return new Notification<IList<Attorney>>
                    {
                        Item = result
                    };
                },
                true);
        }

        protected override Tuple<IList<EFileTexasAttorneyModel>, Notification> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<EFileTexasAttorneyModel>, Notification>>
        {
        }
    }
}