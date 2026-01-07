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
	public sealed class GetSuitStatisticDetails : RequestHandler<GetSuitStatisticDetails.Request, IEnumerable<StatisticResultsModel>>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<StatisticResultsModel>>
		{
			public StatisticRequest StatisticRequest { get; }
			public IList<StatisticDto> SuitSummaryResults { get; }
			public JurisdictionCache JurisdictionCache { get; }
			public SubjurisdictionCache SubjurisdictionCache { get; }

			public Request(StatisticRequest statisticRequest, IList<StatisticDto> suitSummaryResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
			{
				StatisticRequest = statisticRequest;
				SuitSummaryResults = suitSummaryResults;
				JurisdictionCache = jurisdictionCache;
				SubjurisdictionCache = subjurisdictionCache;
			}
		}

		private static IEnumerable<StatisticResultsModel> Get(StatisticRequest request, IList<StatisticDto> suitSummaryResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			var reportTypes = request.StatisticReportTypes.Where(x => x.SystemType == StatisticReportSystemType.Suit);
			foreach (var reportType in reportTypes)
			{
				var statisticDtos = suitSummaryResults.Where(x => x.Section == reportType.ReportSection).ToList();
				if (!statisticDtos.Any())
				{
					continue;
				}

				var section = reportType.ReportSection.SuitStatisticColumnLabel;
				var statisticResultsModel = new StatisticResultsModel
				{
					Values = statisticDtos
                        .Select(x => GetStatisticDtoDisplayModel(jurisdictionCache, subjurisdictionCache, x))
                        .Select(x => new List<string>
					    {
						    x.PrimaryCounty,
						    x.FilingCounty,
						    x.JurisdictionName,
						    x.SubjurisdictionName,
						    x.Statistic,
						    x.EventDate,
						    x.CreateDate,
						    x.CaseControlNumber,
						    x.CauseNumber,
						    x.NumberOfItems,
						    x.NumberOfDefendants,
						    x.NumberOfAccounts,
						    x.BaseTax,
						    x.TotalDue
					    })
                        .ToList(),
					Keys = new List<string>
					{
						"Primary County",
						"Filing County",
						"Jurisdiction",
						"Subjurisdiction",
						"Statistic - " + section,
						"Event Date",
						"Create Date",
						"Case Control Number",
						"Cause Number",
						"Items",
						"Defendants",
						"Properties",
						"Base Tax",
						"Total Due"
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
                FilingCounty = x.SuitFilingCounty?.Name,
                JurisdictionName = jurisdictionCache.Get(x.JurisdictionCode).ContractSortName,
                SubjurisdictionName = string.IsNullOrEmpty(x.SubjurisdictionCode) ? "" : subjurisdictionCache.TryGet(Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode))?.ContractSortName ?? "",
                Statistic = x.BankruptcyCaseEventStatusChangeDescription ?? x.CaseEventType.GetCaseEventDescription(x.DocumentType, x.LetterType, x.SuitType, x.JudgmentType),
                EventDate = (x.EventDate ?? x.CreateDate).DisplayAs_9_23_1976(),
                CreateDate = x.CreateDate.DisplayAs_9_23_1976(),
                CaseControlNumber = x.CaseControlNumber,
                CauseNumber = x.CauseNumber,
                NumberOfItems = x.NumberOfItems.ToString(),
                NumberOfDefendants = x.NumberOfDefendants.ToString(),
                NumberOfAccounts = x.NumberOfAccounts.ToString(),
                BaseTax = x.BaseTax.FormatAsDollarValue(),
                TotalDue = x.TotalDue.FormatAsDollarValue()
            };
        }

        protected override IEnumerable<StatisticResultsModel> Handle(Request request)
		{
			return Get(request.StatisticRequest, request.SuitSummaryResults, request.JurisdictionCache, request.SubjurisdictionCache);
		}
	}
}