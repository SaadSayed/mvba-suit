using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class EnsureCodesAreCachedForCourt : RequestHandler<EnsureCodesAreCachedForCourt.Request, bool>
    {
        private readonly ICourtCodeService _courtCodeService;
        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public EnsureCodesAreCachedForCourt(
            ICourtCodeService courtCodeService,
            IMediator mediator,
            IUsLegalProClient usLegalProClient)
        {
            _courtCodeService = courtCodeService;
            _mediator = mediator;
            _usLegalProClient = usLegalProClient;
        }

        private bool CacheCodes(string courtCode, bool ignoreCache, County county)
        {
            if (string.IsNullOrEmpty(courtCode))
            {
                return false;
            }

            var efilingApi = _mediator.GetEFilingApi(county);

            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    _mediator.Send(new IsEfilingEnabledByCourt.Request(courtCode)).Wait();
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            // alphabetical

            if (CacheCaseCategoryCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheCaseTypeCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheCountryCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheDamageAmountCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheDocumentTypeCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheFileTypeCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheFilerTypeCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheFilingCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheFilingComponentCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheNameSuffixCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheOptionalServiceCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CachePartyTypeCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheRemedyCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            if (CacheStateCodes(courtCode, efilingApi, ignoreCache))
            {
                return true;
            }

            return false;
        }

        private bool CacheStateCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetStateCodes(courtCode, "", policy.Item1, ignoreCache);
                }
                else
                {
                    var stateCodesRequest = new StateCodesRequest
                    {
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    stateCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetStateCodes(stateCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheCountryCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetCountryCodes(courtCode, policy.Item1, ignoreCache);
                }
                else
                {
                    var request = new CountryCodesRequest
                    {
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    request.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetCountryCodes(request);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheNameSuffixCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetNameSuffixCodes(courtCode, policy.Item1, ignoreCache);
                }
                else
                {
                    var nameSuffixCodesRequest = new NameSuffixCodesRequest
                    {
                        CourtCode = courtCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    nameSuffixCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetNameSuffixCodes(nameSuffixCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CachePartyTypeCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetPartyTypeCodes(courtCode, "", policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var partyTypeCodesRequest = new PartyTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseTypeCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    partyTypeCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetPartyTypeCodes(partyTypeCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheDocumentTypeCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetDocumentTypeCodes(courtCode, "", policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var documentTypeCodesRequest = new DocumentTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    documentTypeCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetDocumentTypeCodes(documentTypeCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheFilingCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetFilingCodes(courtCode, "", "", policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var filingCodesRequest = new FilingCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseTypeCode = null,
                        CaseCategoryCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    filingCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetFilingCodes(filingCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheFileTypeCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetFileTypeCodes(courtCode, policy.Item1, ignoreCache);
                }
                else
                {
                    // not implemented by US Legal Pro
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheFilerTypeCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetFilerTypeCodes(courtCode, policy.Item1, ignoreCache);
                }
                else
                {
                    var filerTypeCodesRequest = new FilerTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    filerTypeCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetFilerTypeCodes(filerTypeCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheCaseCategoryCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetCaseCategoryCodes(courtCode, policy.Item1, ignoreCache);
                }
                else
                {
                    var caseCategoryCodesRequest = new CaseCategoryCodesRequest
                    {
                        CourtCode = courtCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    caseCategoryCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetCaseCategoryCodes(caseCategoryCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheCaseTypeCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetCaseTypeCodes(courtCode, "", policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var caseTypeCodesRequest = new CaseTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseCategoryCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    caseTypeCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetCaseTypeCodes(caseTypeCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheDamageAmountCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetDamageAmountCodes(courtCode, null, policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var damageAmountCodesRequest = new DamageAmountCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseCategoryCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    damageAmountCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetDamageAmountCodes(damageAmountCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheRemedyCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetRemedyCodes(courtCode, null, policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var procedureRemedyCodesRequest = new ProcedureRemedyCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseCategoryCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    procedureRemedyCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetProcedureRemedyCodes(procedureRemedyCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheFilingComponentCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetFilingComponentCodes(courtCode, null, policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var filingComponentCodesRequest = new FilingComponentCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    filingComponentCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetFilingComponentCodes(filingComponentCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        private bool CacheOptionalServiceCodes(string courtCode, EFilingApi eFilingApi, bool ignoreCache)
        {
            try
            {
                if (eFilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return true;
                    }
                    _courtCodeService.GetOptionalServiceCodes(courtCode, null, policy.Item1, ignoreCache);
                }
                else
                {
                    // clears cache, doesn't fetch
                    var optionalServiceCodesRequest = new OptionalServiceCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = null,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    optionalServiceCodesRequest.WebRequestInfo.IgnoreCache = ignoreCache;
                    _usLegalProClient.GetOptionalServiceCodes(optionalServiceCodesRequest);
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("receiving the HTTP response"))
                {
                    // bail early and reset
                    return true;
                }
            }

            return false;
        }

        protected override bool Handle(Request request)
        {
            return CacheCodes(request.CourtCode, request.IgnoreCache, request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(string courtCode, County county, bool ignoreCache = false)
            {
                CourtCode = courtCode;
                County = county;
                IgnoreCache = ignoreCache;
            }

            public string CourtCode { get; }
            public County County { get; }
            public bool IgnoreCache { get; }
        }
    }
}