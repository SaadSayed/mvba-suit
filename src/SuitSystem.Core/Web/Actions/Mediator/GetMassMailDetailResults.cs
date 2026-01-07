using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Service.Statistics;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMassMailDetailResults : RequestHandler<GetMassMailDetailResults.Request, StatisticResultsModel>
    {
        private static StatisticResultsModel Get(MassMailStatisticResult massMailDetailResults, StatisticReportGranularityType statisticRequestStatisticReportGranularityType)
        {
            var details = statisticRequestStatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics ? massMailDetailResults.SubjurisdictionDetails : massMailDetailResults.JurisdictionDetails;

            if (details?.Any() == true)
            {
                var statisticDtoDisplayModels = details
                    .Select(GetStatisticDtoDisplayModel)
                    .ToList();

                if (statisticRequestStatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics)
                {
                    return new StatisticResultsModel
                    {
                        Values = statisticDtoDisplayModels
                            .Select(x => new List<string>
                            {
                                x.JurisdictionName,
                                x.SubjurisdictionName,
                                x.LetterType,
                                x.AccountNumber,
                                x.CreateDate,
                                x.EventDate,
                                x.CurrentStatus,
                                x.RunType,
                                x.LetterCount,
                                x.NumberOfItems,
                                x.BaseTax,
                                x.TotalDue
                            })
                            .ToList(),
                        Keys = new List<string>
                        {
                            "Jurisdiction",
                            "Subjurisdiction",
                            "Letter Type",
                            "Work Order Number",
                            "Letter Date",
                            "Transaction Date",
                            "Calc Mo/Yr",
                            "Run Type",
                            "Letter Count",
                            "Property Count",
                            "Total Base Tax",
                            "Total Calc Tax"
                        },
                        Format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\",\"{10}\",\"{11}\""
                    };
                }

                return new StatisticResultsModel
                {
                    Values = statisticDtoDisplayModels
                        .Select(x => new List<string>
                        {
                            x.JurisdictionName,
                            x.LetterType,
                            x.AccountNumber,
                            x.CreateDate,
                            x.EventDate,
                            x.CurrentStatus,
                            x.RunType,
                            x.LetterCount,
                            x.NumberOfItems,
                            x.BaseTax,
                            x.TotalDue
                        })
                        .ToList(),
                    Keys = new List<string>
                    {
                        "Jurisdiction",
                        "Letter Type",
                        "Work Order Number",
                        "Letter Date",
                        "Transaction Date",
                        "Calc Mo/Yr",
                        "Run Type",
                        "Letter Count",
                        "Property Count",
                        "Total Base Tax",
                        "Total Calc Tax"
                    },
                    Format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\",\"{10}\""
                };
            }

            return new StatisticResultsModel();
        }

        private static StatisticDtoDisplayModel GetStatisticDtoDisplayModel(MassMailStatisticDetail x)
        {
            return new StatisticDtoDisplayModel
            {
                JurisdictionName = x.JurisdictionName,
                SubjurisdictionName = x.SubjurisdictionName,
                LetterType = x.LetterTypeName,
                AccountNumber = x.WorkOrderNumber,
                CreateDate = x.LetterDate,
                EventDate = x.TransactionDate,
                CurrentStatus = x.CalcMonthYear,
                RunType = x.RunType,
                NumberOfItems = x.PropertyCountWithCommas,
                LetterCount = x.LetterCountWithCommas,
                BaseTax = x.TotalBaseTaxAsDollarValue,
                TotalDue = x.TotalCalculatedTaxAsDollarValue
            };
        }

        protected override StatisticResultsModel Handle(Request request)
        {
            return Get(request.MassMailSummaryResults, request.StatisticRequestStatisticReportGranularityType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<StatisticResultsModel>
        {
            public Request(MassMailStatisticResult massMailSummaryResults, StatisticReportGranularityType statisticRequestStatisticReportGranularityType)
            {
                MassMailSummaryResults = massMailSummaryResults;
                StatisticRequestStatisticReportGranularityType = statisticRequestStatisticReportGranularityType;
            }

            public MassMailStatisticResult MassMailSummaryResults { get; }
            public StatisticReportGranularityType StatisticRequestStatisticReportGranularityType { get; }
        }
    }
}