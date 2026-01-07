using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;

using TexasCourtFiling.Services.eFileTexas;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class GetEFileTexasCourts : RequestHandler<GetEFileTexasCourts.Request, Tuple<IList<CourtInfo>, Notification>>
	{

		private readonly ICourtCodeService _courtCodeService;
		private readonly IEFileTexasCachedInfoCommon _common;
        private readonly IUsLegalProClient _usLegalProClient;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
		public GetEFileTexasCourts(
			IMediator mediator,
			ICourtCodeService courtCodeService,
			IEFileTexasCachedInfoCommon common,
            IUsLegalProClient usLegalProClient)
		{
            _mediator = mediator;
            _courtCodeService = courtCodeService;
			_common = common;
            _usLegalProClient = usLegalProClient;
        }

		protected override Tuple<IList<CourtInfo>, Notification> Handle(Request request)
		{
            var efilingApi = _mediator.GetEFilingApi();
            try
            {
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var courtList = _courtCodeService.GetCourtList();
                    var items= courtList
                        .Select(x => new CourtInfo
                        {
                            Code = x.code,
                            Name = x.name,
                            FilingType = EFileTexasFilingType.GetFor(!(x.initial is null) && x.initial == true, !(x.subsequent is null) && x.subsequent == true),
                            AllowFilingIntoNonIndexedCase = x.allowfilingintononindexedcase,
                            EnvelopeLevelCommentConfiguration = OptionalRequiredNotAllowed.GetFor(x.envelopelevelcommentconfiguration)
                        })
                        .OrderBy(x => x.Name)
                        .ToArray();
                    return new Tuple<IList<CourtInfo>, Notification>(items, Notification.Empty);
                }

                // US Legal Pro
                var codesRequest = new CourtCodesRequest
                {
                    WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                };
                var response = _usLegalProClient.GetCourtCodes(codesRequest);
                if (response.Errors.Any(x => x.ErrorCode != "0"))
                {
                    return new Tuple<IList<CourtInfo>, Notification>(new List<CourtInfo>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                }

                var codes = response.Items
                    .Select(x => new CourtInfo
                    {
                        Code = x.Code,
                        Name = x.Name,
                        FilingType = EFileTexasFilingType.GetFor(x.Initial, x.Subsequent),
                        AllowFilingIntoNonIndexedCase = x.AllowFilingIntoNonIndexedCase,
                        EnvelopeLevelCommentConfiguration = OptionalRequiredNotAllowed.NotAllowed // not returned by US Legal Pro
                    })
                    .ToList();
                return new Tuple<IList<CourtInfo>, Notification>(codes, Notification.Empty);
            }
			catch (Exception exception)
            {
                var reportException = _common.ReportException<IList<CourtInfo>>("get court list ", exception);
                return new Tuple<IList<CourtInfo>, Notification>(new List<CourtInfo>(), reportException);
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<CourtInfo>, Notification>>
        {
        }
    }
}