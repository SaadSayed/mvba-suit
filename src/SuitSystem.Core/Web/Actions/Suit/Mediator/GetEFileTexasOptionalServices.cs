using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasOptionalServices : RequestHandler<GetEFileTexasOptionalServices.Request, Tuple<IList<SimpleEFileTexasCode>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasOptionalServices(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<SimpleEFileTexasCode>, Notification> Get(string courtCode, string filingCode)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();
            IList<SimpleEFileTexasCode> serviceCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), policy.Item2);
                    }
                    serviceCodes = _courtCodeService.GetOptionalServiceCodes(courtCode, filingCode, policy.Item1)
                        .Where(x => x.filingcodeid == filingCode || string.IsNullOrEmpty(x.filingcodeid))
                        .Select(x =>
                        {
                            string simpleEFileTexasCodeFee = null;
                            if (decimal.TryParse(x.fee, out decimal fee))
                            {
                                simpleEFileTexasCodeFee = fee.FormatAsDollarValue();
                            }

                            return new SimpleEFileTexasCode
                            {
                                Code = x.code,
                                Name = x.name,
                                Fee = simpleEFileTexasCodeFee,
                                HasMultiplier = x.multiplier,
                                IsRequired = x.required
                            };
                        })
                        .ToList();
                }
                else
                {
                    var optionalServiceCodesRequest = new OptionalServiceCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = filingCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetOptionalServiceCodes(optionalServiceCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    serviceCodes = response.Items
                        .Where(x => x.FilingCode == filingCode || string.IsNullOrEmpty(x.FilingCode))
                        .Select(GetSimpleEFileTexasCode)
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get optional service codes for " + courtCode + " filing code " + filingCode, exception);
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), reportException);
            }

            var simpleEFileTexasCodes = serviceCodes.Distinct().OrderBy(x => x.Name).ToArray();
            return new Tuple<IList<SimpleEFileTexasCode>, Notification>(simpleEFileTexasCodes, Notification.Empty);
        }

        private static SimpleEFileTexasCode GetSimpleEFileTexasCode(OptionalServiceCode x)
        {
            return new SimpleEFileTexasCode
            {
                Code = x.Code,
                Name = x.Name,
                Fee = x.Fee.FormatAsDecimalValue(2),
                HasMultiplier = x.IsMultiplier,
                IsRequired = false // not returned by US Legal Pro
            };
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<SimpleEFileTexasCode>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode, request.FilingCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<SimpleEFileTexasCode>, Notification>>
        {
            public Request(string courtCode, string filingCode)
            {
                CourtCode = courtCode;
                FilingCode = filingCode;
            }

            public string CourtCode { get; }
            public string FilingCode { get; }
        }
    }
}