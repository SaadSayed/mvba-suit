using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Statistics;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetBankruptcyStatusStatistics : RequestHandler<GetBankruptcyStatusStatistics.Request, IEnumerable<StatisticResultsModel>>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<StatisticResultsModel>>
		{
			public StatisticRequest StatisticRequest { get; }
			public IList<StatisticDto> BankruptcySummaryResults { get; }
			public JurisdictionCache JurisdictionCache { get; }
			public SubjurisdictionCache SubjurisdictionCache { get; }

			public Request(StatisticRequest statisticRequest, IList<StatisticDto> bankruptcySummaryResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
			{
				StatisticRequest = statisticRequest;
				BankruptcySummaryResults = bankruptcySummaryResults;
				JurisdictionCache = jurisdictionCache;
				SubjurisdictionCache = subjurisdictionCache;
			}
		}

		private static IEnumerable<StatisticResultsModel> Get(StatisticRequest request, IList<StatisticDto> bankruptcySummaryResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			var reportTypes = request.StatisticReportTypes.Where(x => x.SystemType == StatisticReportSystemType.Bankruptcy);
			foreach (var reportType in reportTypes)
			{
				var statisticDtos = bankruptcySummaryResults.Where(x => x.Section == reportType.ReportSection).ToList();
				if (!statisticDtos.Any())
				{
					continue;
				}

				var statisticResultsModel = new StatisticResultsModel
				{
					Values = statisticDtos
                        .Select(x => GetStatisticDtoDisplayModel(jurisdictionCache, subjurisdictionCache, x))
                        .Select(x => new List<string>
					    {
						    x.PrimaryCounty,
						    x.JurisdictionName,
						    x.SubjurisdictionName,
						    x.Statistic,
						    x.CurrentStatus,
						    x.EventDate,
						    x.CreateDate,
						    x.CaseControlNumber,
						    x.AccountNumber,
						    x.BaseTax,
						    x.TotalDue
					    })
                        .ToList(),
					Keys = new List<string>
					{
						"Primary County",
						"Jurisdiction",
						"Subjurisdiction",
						"Statistic - Status",
						"Current Status",
						"Event Date",
						"Create Date",
						"Case Number",
						"Account",
						"Base Tax",
						"Total Claimed"
					}
				};
				yield return statisticResultsModel;
			}
		}

        private static StatisticDtoDisplayModel GetStatisticDtoDisplayModel(JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache, StatisticDto x)
        {
            return new StatisticDtoDisplayModel
            {
                PrimaryCounty = jurisdictionCache.Get(x.JurisdictionCode).County.Name,
                JurisdictionName = jurisdictionCache.Get(x.JurisdictionCode).ContractSortName,
                SubjurisdictionName = string.IsNullOrEmpty(x.SubjurisdictionCode) ? "" : subjurisdictionCache.TryGet(Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode))?.ContractSortName ?? "",
                Statistic = x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType),
                CurrentStatus = x.BankruptcyCurrentStatusDescription,
                EventDate = (x.EventDate ?? x.CreateDate).DisplayAs_9_23_1976(),
                CreateDate = x.CreateDate.DisplayAs_9_23_1976(),
                CaseControlNumber = x.CaseControlNumber,
                AccountNumber = x.AccountNumber,
                BaseTax = x.BaseTax.FormatAsDollarValue(),
                TotalDue = x.TotalDue.FormatAsDollarValue()
            };
        }

        protected override IEnumerable<StatisticResultsModel> Handle(Request request)
		{
			return Get(request.StatisticRequest, request.BankruptcySummaryResults, request.JurisdictionCache, request.SubjurisdictionCache);
		}
	}
}