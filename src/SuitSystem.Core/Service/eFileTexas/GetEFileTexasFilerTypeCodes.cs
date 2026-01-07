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
    public sealed class GetEFileTexasFilerTypeCodes : RequestHandler<GetEFileTexasFilerTypeCodes.Request, Tuple<IList<FilerTypeInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilerTypeCodes(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<FilerTypeInfo>, Notification> Get(string courtCode)
        {
            if (string.IsNullOrEmpty(courtCode))
            {
                return new Tuple<IList<FilerTypeInfo>, Notification>(new List<FilerTypeInfo>(), Notification.Empty);
            }
 
            var efilingApi = _mediator.GetEFilingApi();

            IList<FilerTypeInfo> filerTypeCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<FilerTypeInfo>, Notification>(new List<FilerTypeInfo>(), policy.Item2);
                    }

                    filerTypeCodes = _courtCodeService.GetFilerTypeCodes(courtCode, policy.Item1)
                        .Select(x => new FilerTypeInfo
                        {
                            Code = x.code,
                            Name = x.name
                        })
                        .ToList();
                }
                else
                {
                    var filerTypeCodesRequest = new FilerTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetFilerTypeCodes(filerTypeCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<FilerTypeInfo>, Notification>(new List<FilerTypeInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    filerTypeCodes = response.Items
                        .Select(x => new FilerTypeInfo
                        {
                            Code = x.Code,
                            Name = x.Name
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get filer type codes for " + courtCode, exception);
                return new Tuple<IList<FilerTypeInfo>, Notification>(new List<FilerTypeInfo>(), reportException);
            }

            var filerTypeInfos = filerTypeCodes
                .Distinct()
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<FilerTypeInfo>, Notification>(filerTypeInfos, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<FilerTypeInfo>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<FilerTypeInfo>, Notification>>
        {
            public Request(string courtCode)
            {
                CourtCode = courtCode;
            }

            public string CourtCode { get; }
        }
    }
}