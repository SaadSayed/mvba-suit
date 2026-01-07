using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEfilingDetail : RequestHandler<TryGetEfilingDetail.Request, FilingDetailResponse>
    {
        private readonly IMediator _mediator;
        private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IEFMClient _efmClient;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEfilingDetail(
            IMediator mediator,
            IEFileTexasCachedInfoCommon common,
            IEFMClient efmClient,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _common = common;
            _efmClient = efmClient;
            _usLegalProClient = usLegalProClient;
        }

        [CanBeNull]
        private FilingDetailResponse Fetch(string filingGuid, Case @case)
        {
            var request = new FilingDetailRequest
            {
                FilingGuid = filingGuid
            };
            var efilingApi = _mediator.GetEFilingApi(); // default
            var authenticationResponse = _mediator.AuthenticateEFileTexasUser(_common.ServiceUserEmail, _common.ServiceUserPassword, "fetching details for filing " + filingGuid, efilingApi);
            if (!authenticationResponse.Item2.IsValid)
            {
                return new Notification<FilingDetailResponse>(authenticationResponse.Item2);
            }
            var userCredentials = authenticationResponse.Item1;
            if (efilingApi == EFilingApi.EFileTexas)
            {
                // ReSharper disable once PossibleNullReferenceException
                var policy = _mediator.GetCourtPolicy(@case.FilingCounty.EFileTexasCourt.Code);
                if (!policy.Item2.IsValid)
                {
                    return new Notification<FilingDetailResponse>(policy.Item2);
                }

                _common.AddHeader(request, @case, policy.Item1, userCredentials);
            }
            else
            {
                _common.AddHeader(request, @case, null, userCredentials);
            }

            FilingDetailResponse result;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    result = _efmClient.GetFilingDetails(request);
                    try
                    {
                        if (!(result?.MessageReceived is null))
                        {
                            var filePath = _common.CacheService.CreateCachedFilePath("filing_" + filingGuid + EFilingApi.EFileTexas.SourceSuffix);
                            if (_mediator.DeleteFile(filePath))
                            {
                                _mediator.WriteFile(filePath, result.MessageReceived);
                            }
                        }
                    }
#pragma warning disable CS0168 // Variable is declared but never used
                    catch (Exception _)
#pragma warning restore CS0168 // Variable is declared but never used
                    {
                        // ignore error caching the response we received
                    }
                }
                else
                {
                    result = _usLegalProClient.GetFilingDetails(request);
                }
            }
            catch (Exception exception)
            {
                _common.ReportException<FilingDetailResponse>("get filing details for " + @case.ControlNumber, exception);
                return null;
            }

            return result;
        }

        protected override FilingDetailResponse Handle(Request request)
        {
            return Fetch(request.FilingGuid, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FilingDetailResponse>
        {
            public string FilingGuid { get; }
            public Case Case { get; }

            public Request(string filingGuid, Case @case)
            {
                FilingGuid = filingGuid;
                Case = @case;
            }
        }
    }
}