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
    public sealed class GetMassMailSummaryResults : RequestHandler<GetMassMailSummaryResults.Request, StatisticResultsModel>
    {
        private static StatisticResultsModel Get(MassMailStatisticResult massMailSummaryResults, StatisticReportGranularityType statisticRequestStatisticReportGranularityType)
        {
            var summary = statisticRequestStatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics ? massMailSummaryResults.SubjurisdictionSummary : massMailSummaryResults.JurisdictionSummary;

            if (summary?.Any() == true)
            {
                var statisticDtoDisplayModels = summary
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
                            "Letter Count",
                            "Property Count",
                            "Total Base Tax",
                            "Total Calc Tax"
                        },
                        Format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\""
                    };
                }

                return new StatisticResultsModel
                {
                    Values = statisticDtoDisplayModels
                        .Select(x => new List<string>
                        {
                            x.JurisdictionName,
                            x.LetterType,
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
                        "Letter Count",
                        "Property Count",
                        "Total Base Tax",
                        "Total Calc Tax"
                    },
                    Format = "\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\""
                };
            }

            return new StatisticResultsModel();
        }

        private static StatisticDtoDisplayModel GetStatisticDtoDisplayModel(MassMailStatisticSummary x)
        {
            return new StatisticDtoDisplayModel
            {
                JurisdictionName = x.JurisdictionName,
                SubjurisdictionName = x.SubjurisdictionName,
                LetterType = x.LetterTypeName,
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