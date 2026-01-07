using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class GetEFileTexasCaseTypes : RequestHandler<GetEFileTexasCaseTypes.Request, Tuple<IList<CaseTypeInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseTypes(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<CaseTypeInfo>, Notification> Get(string courtCode, string caseCategoryCode, bool isSubsequentCourtConfigurationPage)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(caseCategoryCode))
            {
                return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), Notification.Empty);
            }

            var courts = _mediator.GetEFileTexasCourtList();
            if (!courts.Item2.IsValid)
            {
                return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), courts.Item2);
            }

            var courtInfo = courts.Item1.FirstOrDefault(x => x.Code == courtCode);
            if (courtInfo is null)
            {
                return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), Notification.ErrorFor("Unable to find court with code " + courtCode + " in the court list."));
            }

            var allowFilingIntoNonIndexedCase = courtInfo.AllowFilingIntoNonIndexedCase;

            var efilingApi = _mediator.GetEFilingApi();

            IList<CaseTypeInfo> caseTypeCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), policy.Item2);
                    }
                    caseTypeCodes = _courtCodeService.GetCaseTypeCodes(courtCode, caseCategoryCode, policy.Item1)
                        .Select(x => new CaseTypeInfo
                        {
                            Code = x.code,
                            Name = !(x.initial is null) && x.initial == true ? x.name : string.Format("{0}  (S)", x.name),
                            FilingType = !(x.initial is null) && x.initial == true ? EFileTexasFilingType.Initial : EFileTexasFilingType.Subsequent
                        })
                        .ToList();
                }
                else
                {
                    var caseTypeCodesRequest = new CaseTypeCodesRequest
                    {
                        CourtCode = courtCode,
                         CaseCategoryCode = caseCategoryCode,
                         IsInitial = !isSubsequentCourtConfigurationPage,
                         WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetCaseTypeCodes(caseTypeCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }
                    caseTypeCodes = response.Items
                        .Select(x => new CaseTypeInfo
                        {
                            Code = x.Code,
                            Name = x.Initial ? x.Name : $"{x.Name}  (S)",
                            FilingType = x.Initial ? EFileTexasFilingType.Initial : EFileTexasFilingType.Subsequent
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get case type codes for " + courtCode + " case category " + caseCategoryCode, exception);
                return new Tuple<IList<CaseTypeInfo>, Notification>(new List<CaseTypeInfo>(), reportException);
            }

            var eFileTexasConfigurations = caseTypeCodes
                .Distinct()
                .Where(x => x.FilingType == EFileTexasFilingType.Initial ||
                            (!allowFilingIntoNonIndexedCase // per Aeridy, bugz: 29608
                             && isSubsequentCourtConfigurationPage && x.FilingType == EFileTexasFilingType.Subsequent) // bugz: 43791
                )
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<CaseTypeInfo>, Notification>(eFileTexasConfigurations, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<CaseTypeInfo>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode, request.CaseCategoryCode, request.IsSubsequentCourtConfigurationPage);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CaseTypeInfo>, Notification>>
        {
            public Request(string courtCode, string caseCategoryCode, bool isSubsequentCourtConfigurationPage)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                IsSubsequentCourtConfigurationPage = isSubsequentCourtConfigurationPage;
            }

            public string CourtCode { get; }
            public string CaseCategoryCode { get; }

            public bool IsSubsequentCourtConfigurationPage { get; }
        }
    }
}