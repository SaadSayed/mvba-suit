using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingComponentCodes : RequestHandler<GetEFileTexasFilingComponentCodes.Request, Tuple<IList<CourtFilingComponentInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingComponentCodes(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<CourtFilingComponentInfo>, Notification> Get(string courtCode, string filingCode, bool requestIgnoreCache)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return new Tuple<IList<CourtFilingComponentInfo>, Notification>(new List<CourtFilingComponentInfo>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();
            IList<CourtFilingComponentInfo> filingCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<CourtFilingComponentInfo>, Notification>(new List<CourtFilingComponentInfo>(), policy.Item2);
                    }

                    filingCodes = _courtCodeService.GetFilingComponentCodes(courtCode, filingCode, policy.Item1, requestIgnoreCache)
                        .Select(x => new CourtFilingComponentInfo
                        {
                            Code = x.code,
                            Name = x.name,
                            AllowMultiple = x.allowmultiple,
                            Required = x.required
                        })
                        .ToList();
                }
                else
                {
                    var filingComponentCodesRequest = new FilingComponentCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = filingCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    filingComponentCodesRequest.WebRequestInfo.IgnoreCache = requestIgnoreCache;
                    var response = _usLegalProClient.GetFilingComponentCodes(filingComponentCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<CourtFilingComponentInfo>, Notification>(new List<CourtFilingComponentInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    filingCodes = response.Items
                        .Select(x => new CourtFilingComponentInfo
                        {
                            Code = x.Code,
                            Name = x.Name,
                            AllowMultiple = x.AllowMultiple,
                            Required = x.IsRequired
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get filing component codes for " + courtCode + " filing code " + filingCode, exception);
                return new Tuple<IList<CourtFilingComponentInfo>, Notification>(new List<CourtFilingComponentInfo>(), reportException);
            }

            var courtFilingComponentInfos = filingCodes
                .Distinct()
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<CourtFilingComponentInfo>, Notification>(courtFilingComponentInfos, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<CourtFilingComponentInfo>, Notification> Handle(Request request)
        {
            var result = Get(request.CourtCode, request.FilingCode, request.IgnoreCache);
            if (result.Item2.HasErrors && !request.IgnoreCache)
            {
                result = Get(request.CourtCode, request.FilingCode, true);
                if (result.Item2.HasErrors && !request.IgnoreCache)
                {
                    result = Get(request.CourtCode, request.FilingCode, true);
                    if (result.Item2.HasErrors && !request.IgnoreCache)
                    {
                        result = Get(request.CourtCode, request.FilingCode, true);
                        if (result.Item2.HasErrors && !request.IgnoreCache)
                        {
                            result = Get(request.CourtCode, request.FilingCode, true);
                            if (result.Item2.HasErrors && !request.IgnoreCache)
                            {
                                result = Get(request.CourtCode, request.FilingCode, true);
                            }
                        }
                    }
                }
            }
            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CourtFilingComponentInfo>, Notification>>
        {
            public Request(string courtCode, string filingCode, bool ignoreCache = false)
            {
                CourtCode = courtCode;
                FilingCode = filingCode;
                IgnoreCache = ignoreCache;
            }

            public string CourtCode { get; }
            public string FilingCode { get; }
            public bool IgnoreCache { get; }
        }
    }
}