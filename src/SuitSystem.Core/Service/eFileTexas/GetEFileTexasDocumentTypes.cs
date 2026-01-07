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
    public sealed class GetEFileTexasDocumentTypes : RequestHandler<GetEFileTexasDocumentTypes.Request, Tuple<IList<DocumentTypeInfo>, Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);

        private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasDocumentTypes(
            IMediator mediator,
            ICourtCodeService courtCodeService,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _courtCodeService = courtCodeService;
            _usLegalProClient = usLegalProClient;
        }

        private Tuple<IList<DocumentTypeInfo>, Notification> Get(string courtCode, string filingCode)
        {
            if (string.IsNullOrEmpty(courtCode) || string.IsNullOrEmpty(filingCode))
            {
                return new Tuple<IList<DocumentTypeInfo>, Notification>(new List<DocumentTypeInfo>(), Notification.Empty);
            }

            var efilingApi = _mediator.GetEFilingApi();

            IList<DocumentTypeInfo> documentTypeCodes;
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(courtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<DocumentTypeInfo>, Notification>(new List<DocumentTypeInfo>(), policy.Item2);
                    }
                    documentTypeCodes = _courtCodeService.GetDocumentTypeCodes(courtCode, filingCode, policy.Item1)
                        .Where(x => x.iscourtuseonly == false)
                        .Select(x => new DocumentTypeInfo
                        {
                            Code = x.code,
                            Name = x.name
                        })
                        .ToList();
                }
                else
                {
                    var documentTypeCodesRequest = new DocumentTypeCodesRequest
                    {
                        CourtCode = courtCode,
                        FilingCode = filingCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetDocumentTypeCodes(documentTypeCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<DocumentTypeInfo>, Notification>(new List<DocumentTypeInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    documentTypeCodes = response.Items
                        .Where(x => x.IsCourtUseOnly == false)
                        .Select(x => new DocumentTypeInfo
                        {
                            Code = x.Code,
                            Name = x.Name
                        })
                        .ToList();
                }
            }
            catch (Exception exception)
            {
                var reportException = ReportException("get document type codes for " + courtCode + " filing code " + filingCode, exception);
                return new Tuple<IList<DocumentTypeInfo>, Notification>(new List<DocumentTypeInfo>(), reportException);
            }

            var documentTypeInfos = documentTypeCodes
                .OrderBy(x => x.Name)
                .ToArray();
            return new Tuple<IList<DocumentTypeInfo>, Notification>(documentTypeInfos, Notification.Empty);
        }

        [NotNull]
        private Notification ReportException([NotNull] string activityDescription, [NotNull] Exception exception)
        {
            efileErrorsLogger.Error("Exception during " + activityDescription + ":" + exception.Message);
            return Notification.ErrorFor("The server was unable to process the request due to an error communicating with eFileTexas.  ref:" + _mediator.CurrentDateTime().TimeOfDay);
        }

        protected override Tuple<IList<DocumentTypeInfo>, Notification> Handle(Request request)
        {
            return Get(request.CourtCode, request.FilingCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<DocumentTypeInfo>, Notification>>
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