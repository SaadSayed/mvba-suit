using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.ApplicationConfiguration;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetCourtPolicy : RequestHandler<GetCourtPolicy.Request, Tuple<PolicyResponse, Notification>>
    {
        private readonly IEFileTexasCachedInfoCommon _common;

        private readonly IEFMClient _efmClient;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtPolicy(
            IMediator mediator,
            IEFileTexasCachedInfoCommon common,
            IApplicationConfigurationSettingProvider applicationConfigurationSettingProvider,
            IEFMClient efmClient)
        {
            _efmClient = efmClient;
            _mediator = mediator;
            _common = common;
        }

        public static string GetPolicyFileName(string courtCode)
        {
            return "policy_" + courtCode.Replace(':', '.');
        }

        private void WriteToDisk(string filePath, Tuple<PolicyResponse, Notification> item)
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

        private Tuple<PolicyResponse, Notification> Fetch(Request request)
        {
            PolicyResponse policy;
            try
            {
                policy = _efmClient.GetPolicy(new PolicyRequest
                {
                    CourtCode = request.CourtCode,
                    FilerIdentification = SubmitEFileTexasFiling.FilerIdentification
                });
            }
            catch (Exception exception)
            {
                var reportException = _common.ReportException<PolicyResponse>("fetch policy for " + request.CourtCode, exception);
                return new Tuple<PolicyResponse, Notification>(null, reportException);
            }

            if (policy.Errors?.Any() == true && policy.Errors[0].ErrorCode != "0")
            {
                return new Tuple<PolicyResponse, Notification>(null, Notification.ErrorFor("Failure fetching policy: " + policy.Errors[0].ErrorText));
            }

            return new Tuple<PolicyResponse, Notification>(policy, Notification.Empty);
        }

        private Tuple<PolicyResponse, Notification> ReadFromDisk(string filePath)
        {
            if (_mediator.FileExists(filePath + CachedEfiletexasCaseFileType.ErrorFileSuffix))
            {
                var notification = _common.LoadErrorMessages<PolicyResponse>(filePath);
                return new Tuple<PolicyResponse, Notification>(notification.Item, notification);
            }

            PolicyResponse result;
            try
            {
                var jsonReaderWriter = new JsonReaderWriter 
                { 
                    UseTypePropertyToMapConcreteObjects = true,
                    UsePrivateSetters = true
                };
                result = jsonReaderWriter.DeserializeFromFile<PolicyResponse>(filePath);
            }
            catch
            {
                result = null;
                _mediator.DeleteFile(filePath);
            }

            return new Tuple<PolicyResponse, Notification>(result, Notification.Empty);
        }

        protected override Tuple<PolicyResponse, Notification> Handle(Request request)
        {
            var partialFilePath = GetPolicyFileName(request.CourtCode);
            if (request.IgnoreCache)
            {
                _common.CacheService.Remove(partialFilePath);
            }
            return _common.CacheService.GetOrUpdate(partialFilePath,
                () => Fetch(request),
                WriteToDisk,
                ReadFromDisk,
                true);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<PolicyResponse, Notification>>
        {
            public Request(string courtCode, bool ignoreCache = false)
            {
                CourtCode = courtCode;
                IgnoreCache = ignoreCache;
            }

            public string CourtCode { get; }
            public bool IgnoreCache { get; }
        }
    }
}