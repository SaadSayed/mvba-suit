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
	public sealed class GetPartyTypes : RequestHandler<GetPartyTypes.Request, Tuple<IList<SimpleEFileTexasCode>, Notification>>
	{

		private readonly ICourtCodeService _courtCodeService;
        private readonly IUsLegalProClient _usLegalProClient;

        private readonly IEFileTexasCachedInfoCommon _common;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetPartyTypes(
			ICourtCodeService courtCodeService,
			IEFileTexasCachedInfoCommon common,
			IMediator mediator, 
			ISystemService systemService,
            IUsLegalProClient usLegalProClient)
		{
			_courtCodeService = courtCodeService;
			_common = common;
			_mediator = mediator;
            _usLegalProClient = usLegalProClient;
        }

		protected override Tuple<IList<SimpleEFileTexasCode>, Notification> Handle(Request request)
		{
			if (string.IsNullOrEmpty(request.CourtCode) || string.IsNullOrEmpty(request.CaseTypeCode))
			{
				return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.Empty);
			}

            var efilingApi = _mediator.GetEFilingApi();
            IList<SimpleEFileTexasCode> partyTypeCodes;
			try
			{
                if (efilingApi == EFilingApi.EFileTexas)
                {
                    var policy = _mediator.GetCourtPolicy(request.CourtCode);
                    if (!policy.Item2.IsValid)
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), policy.Item2);
                    }

                    var filtered = _courtCodeService.GetPartyTypeCodes(request.CourtCode, request.CaseTypeCode, policy.Item1)
                        .Where(x => x.isavailablefornewparties)
                        .ToList();
                    // distinct by code, prefer the one that has a casetypeid
                    var distinct = filtered
                        .GroupBy(x => x.code)
                        .Select(x => x.OrderBy(y => y.casetypeid is null ? 1 : 0).First());
                    partyTypeCodes = distinct
                        .Select(x => new SimpleEFileTexasCode
                        {
                            Code = x.code,
                            Name = x.name,
                            IsRequired = !(x.casetypeid is null)
                        })
                        .ToList();
                }
                else
                {
                    var partyTypeCodesRequest = new PartyTypeCodesRequest
                    {
                        CourtCode = request.CourtCode,
                        CaseTypeCode = request.CaseTypeCode,
                        WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(null)).Result
                    };
                    var response = _usLegalProClient.GetPartyTypeCodes(partyTypeCodesRequest);
                    if (response.Errors.Any(x => x.ErrorCode != "0"))
                    {
                        return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), Notification.ErrorFor(response.Errors.First(x => x.ErrorCode != "0").ErrorText));
                    }

                    var filtered = response.Items
                        .Where(x => x.IsAvailableForNewParties)
                        .ToList();
                    // distinct by code, prefer the one that has a CaseTypeCode
                    var distinct = filtered
                        .GroupBy(x => x.Code)
                        .Select(x => x.OrderBy(y => null == y.CaseTypeCode ? 1 : 0).First());
                    partyTypeCodes = distinct
                        .Select(x => new SimpleEFileTexasCode
                        {
                            Code = x.Code,
                            Name = x.Name,
                            IsRequired = !string.IsNullOrEmpty(x.CaseTypeCode)
                        })
                        .ToList();
                }
            }
			catch (Exception exception)
            {
                var reportException = _common.ReportException<IList<SimpleEFileTexasCode>>("get party type codes for " + request.CourtCode + " case type " + request.CaseTypeCode, exception);
                return new Tuple<IList<SimpleEFileTexasCode>, Notification>(new List<SimpleEFileTexasCode>(), reportException);
            }
			var converted = partyTypeCodes
                .OrderBy(x => x.Name)
                .ToArray();
			return new Tuple<IList<SimpleEFileTexasCode>, Notification>(converted, Notification.Empty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<IList<SimpleEFileTexasCode>, Notification>>
        {
            public Request(string courtCode, string caseTypeCode)
            {
                CourtCode = courtCode;
                CaseTypeCode = caseTypeCode;
            }

            public string CourtCode { get; }
            public string CaseTypeCode { get; }
        }
    }
}