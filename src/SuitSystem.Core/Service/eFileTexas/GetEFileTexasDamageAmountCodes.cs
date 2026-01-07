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
    public sealed class GetEFileTexasDamageAmountCodes : RequestHandler<GetEFileTexasDamageAmountCodes.Request, Tuple<IList<DamageAmountCodeInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasDamageAmountCodes(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<DamageAmountCodeInfo>, Notification> Get(string courtCode, string caseCategoryCode)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(caseCategoryCode))
            {
                return new Tuple<IList<DamageAmountCodeInfo>, Notification>(new List<DamageAmountCodeInfo>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();
            IList<DamageAmountCodeInfo> damageAmountCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<DamageAmountCodeInfo>, Notification>(new List<DamageAmountCodeInfo>(), policy.Item2);
                    }

                    damageAmountCodes = _courtCodeService.GetDamageAmountCodes(courtCode, caseCategoryCode, policy.Item1)
                        .Select(x => new DamageAmountCodeInfo
                        {
                            Code = x.code,
                            Name = x.name,
                            FilingType = EFileTexasFilingType.Initial
                        })
                        .ToList();
                }
                else
                {
                    var damageAmountCodesRequest = new DamageAmountCodesRequest
                    {
                        CourtCode = courtCode,
                        CaseCategoryCode = caseCategoryCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetDamageAmountCodes(damageAmountCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<DamageAmountCodeInfo>, Notification>(new List<DamageAmountCodeInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    damageAmountCodes = response.Items
                        .Select(x => new DamageAmountCodeInfo
                        {
                            Code = x.Code,
                            Name = x.Name,
                            FilingType = EFileTexasFilingType.Initial
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get damage amount codes for " + courtCode + " case category " + caseCategoryCode, exception);
                return new Tuple<IList<DamageAmountCodeInfo>, Notification>(new List<DamageAmountCodeInfo>(), reportException);
            }

            var eFileTexasConfigurations = damageAmountCodes
                .Distinct()
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<DamageAmountCodeInfo>, Notification>(eFileTexasConfigurations, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<DamageAmountCodeInfo>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode, request.CaseCategoryCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<DamageAmountCodeInfo>, Notification>>
        {
            public Request(string courtCode, string caseCategoryCode)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
            }

            public string CourtCode { get; }
            public string CaseCategoryCode { get; }
        }
    }
}