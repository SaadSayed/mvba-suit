using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetFilingCodes : RequestHandler<GetFilingCodes.Request, Tuple<IList<SimpleEFileTexasCode>, Notification>>
    {
        private readonly IEFileTexasCachedInfoCommon _common;

        private readonly ICourtCodeService _courtCodeService;
        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public GetFilingCodes(
            ISystemService systemService,
            ICourtCodeService courtCodeService,
            IEFileTexasCachedInfoCommon common,
            IMediator mediator,
            IUsLegalProClient usLegalProClient)
        {
            _courtCodeService = courtCodeService;
            _common = common;
            _mediator = mediator;
            _usLegalProClient = usLegalProClient;
        }

        [NotNull]
        private Tuple<IList<SimpleEFileTexasCode>, Notification> Exec([CanBeNull] string courtCode, [CanBeNull] string caseCategoryCode, [CanBeNull] string caseTypeCode, EFileTexasFilingType eFileTexasFilingType)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(caseCategoryCode) || string.IsNullOrEmpty(caseTypeCode))
            {
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();
            IList<SimpleEFileTexasCode> filingCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), policy.Item2);
                    }

                    filingCodes = _courtCodeService.GetFilingCodes(courtCode, caseTypeCode, caseCategoryCode, policy.Item1)
                        .Where(x => x.iscourtuseonly == false)
                        .Where(x => !(x.casecategory is null))
                        .Select(x => new SimpleEFileTexasCode
                        {
                            Code = x.code,
                            Name = x.name,
                            FilingType = (EFileTexasFilingType.GetFor(x.filingtype) ?? EFileTexasFilingType.None).Key
                        })
                        .ToList();
                }
                else
                {
                    var filingCodesRequest = new FilingCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseTypeCode = caseTypeCode,
                        CaseCategoryCode = caseCategoryCode,
                        IsInitial = eFileTexasFilingType == EFileTexasFilingType.Initial || eFileTexasFilingType == EFileTexasFilingType.Both,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetFilingCodes(filingCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    filingCodes = response.Items
                        .Where(x => x.IsCourtUseOnly == false)
                        .Where(x => !string.IsNullOrEmpty(x.CaseCategory))
                        .Select(x => new SimpleEFileTexasCode
                        {
                            Code = x.Code,
                            Name = x.Name,
                            FilingType = (EFileTexasFilingType.GetFor(x.FilingType) ?? EFileTexasFilingType.None).Key
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = _common.ReportException<IList<SimpleEFileTexasCode>>("get filing codes for " + courtCode + " case type " + caseTypeCode + " case category " + caseCategoryCode, exception);
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), reportException);
            }

            var simpleEFileTexasCodes = filingCodes
                .Distinct()
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<SimpleEFileTexasCode>, Notification>(simpleEFileTexasCodes, Notification.Empty);
        }

        protected override Tuple<IList<SimpleEFileTexasCode>, Notification> Handle(Request request)
        {
            var result = Exec(request.CourtCode, request.CaseCategoryCode, request.CaseTypeCode, request.FilingType);
            if (!result.Item2.IsValid)
            {
                return result;
            }

            if (request.FilingType is null)
            {
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(result.Item1.ToArray(), Notification.Empty);
            }

            var simpleEFileTexasCodes = result.Item1
                .Where(x => x.FilingType == request.FilingType.Key || x.FilingType == EFileTexasFilingType.Both.Key)
                .ToArray();
            return new Tuple<IList<SimpleEFileTexasCode>, Notification>(simpleEFileTexasCodes, Notification.Empty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<SimpleEFileTexasCode>, Notification>>
        {
            public Request(string courtCode, string caseCategoryCode, string caseTypeCode, EFileTexasFilingType filingType)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                CaseTypeCode = caseTypeCode;
                FilingType = filingType;
            }

            public string CourtCode { get; }
            public string CaseCategoryCode { get; }
            public string CaseTypeCode { get; }
            public EFileTexasFilingType FilingType { get; }
        }
    }
}