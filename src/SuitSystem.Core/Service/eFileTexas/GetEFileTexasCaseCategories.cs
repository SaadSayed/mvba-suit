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
    public sealed class GetEFileTexasCaseCategories : RequestHandler<GetEFileTexasCaseCategories.Request, Tuple<IList<CaseCategoryInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasCaseCategories(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<CaseCategoryInfo>, Notification> Get(string courtCode)
        {
            if (string.IsNullOrEmpty(courtCode))
            {
                return new Tuple<IList<CaseCategoryInfo>, Notification>(new List<CaseCategoryInfo>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();

            IList<CaseCategoryInfo> caseCategoryCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<CaseCategoryInfo>, Notification>(new List<CaseCategoryInfo>(), policy.Item2);
                    }
                    caseCategoryCodes = _courtCodeService.GetCaseCategoryCodes(courtCode, policy.Item1)
                        .Select(x => new CaseCategoryInfo
                        {
                            Code = x.code,
                            Name = x.name
                        })
                        .ToList();
                }
                else
                {
                    var caseCategoryCodesRequest = new CaseCategoryCodesRequest
                    {
                        CourtCode = courtCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetCaseCategoryCodes(caseCategoryCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<CaseCategoryInfo>, Notification>(new List<CaseCategoryInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }
                    caseCategoryCodes = response.Items
                        .Select(x=> new CaseCategoryInfo
                        {
                            Code = x.Code,
                            Name = x.Name
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get case category codes for " + courtCode, exception);
                return new Tuple<IList<CaseCategoryInfo>, Notification>(new List<CaseCategoryInfo>(), reportException);
            }

            var caseCategoryInfos = caseCategoryCodes
                .Distinct()
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<CaseCategoryInfo>, Notification>(caseCategoryInfos, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<CaseCategoryInfo>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CaseCategoryInfo>, Notification>>
        {
            public Request(string courtCode)
            {
                CourtCode = courtCode;
            }

            public string CourtCode { get; }
        }
    }
}