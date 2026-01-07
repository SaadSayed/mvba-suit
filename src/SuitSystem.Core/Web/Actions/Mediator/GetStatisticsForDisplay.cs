using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetStatisticsForDisplay : RequestHandler<GetStatisticsForDisplay.Request, StatisticResponseModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStatisticsForDisplay(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StatisticResponseModel Get(StatisticRequestComponentModel statisticRequestModel)
        {
            var jurisdictionKeys = statisticRequestModel.Jurisdiction.SelectedValues.Select(x => x.Key).ToList();
            StatisticResponseModel response;
            var statisticRequest = _mediator.Send(new ConvertToStatisticRequest.Request(statisticRequestModel)).Result;
            if (!(statisticRequest.EventDateFrom is null) && !(statisticRequest.EventDateTo is null) && statisticRequest.EventDateTo < statisticRequest.EventDateFrom)
            {
                response = DisplayWithMessage(statisticRequest, new List<Jurisdiction>());
                response.Alert = Alert.Failure("Event Date range is invalid.");
                return response;
            }

            if (!(statisticRequest.CreateDateFrom is null) && !(statisticRequest.CreateDateTo is null) && statisticRequest.CreateDateTo < statisticRequest.CreateDateFrom)
            {
                response = DisplayWithMessage(statisticRequest, new List<Jurisdiction>());
                response.Alert = Alert.Failure("Create Date range is invalid.");
                return response;
            }

            if (!jurisdictionKeys.Any())
            {
                response = DisplayWithMessage(statisticRequest, new List<Jurisdiction>());
                response.Alert = Alert.Failure("Please select one or more Jurisdictions");
                return response;
            }

            var selectedJurisdictions = _mediator.Send(new GetSelectedJurisdictions.Request(jurisdictionKeys)).Result;
            if (statisticRequestModel.ShowSubjurisdictions && !statisticRequestModel.Subjurisdiction.SelectedValues.Any())
            {
                response = DisplayWithMessage(statisticRequest, new List<Jurisdiction>());
                response.Alert = Alert.Failure("You must select at least one subjurisdiction or uncheck 'Show Subjurisdictions' box");
                return response;
            }

            var alert = Alert.Empty();
            if (!statisticRequestModel.CreateDateFrom.IsNullOrEmpty(true))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var createDateFrom = statisticRequestModel.CreateDateFrom.GetDate(); // checked
                if (createDateFrom.Year < SuitSystem.Core.Constants.Years.MinDateYear ||
                    createDateFrom.Year > SuitSystem.Core.Constants.Years.MaxDateYear)
                {
                    alert = Alert.Failure("Invalid Create Date FROM value.");
                    statisticRequest.CreateDateFrom = null;
                }
            }

            if (!statisticRequestModel.CreateDateTo.IsNullOrEmpty(true))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var createDateTo = statisticRequestModel.CreateDateTo.GetDate(); // checked
                if (createDateTo.Year < SuitSystem.Core.Constants.Years.MinDateYear ||
                    createDateTo.Year > SuitSystem.Core.Constants.Years.MaxDateYear)
                {
                    alert = Alert.Failure("Invalid Create Date TO value.");
                    statisticRequest.CreateDateTo = null;
                }
            }

            if (!statisticRequestModel.EventDateFrom.IsNullOrEmpty(true))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var eventDateFrom = statisticRequestModel.EventDateFrom.GetDate(); // checked
                if (eventDateFrom.Year < SuitSystem.Core.Constants.Years.MinDateYear ||
                    eventDateFrom.Year > SuitSystem.Core.Constants.Years.MaxDateYear)
                {
                    alert = Alert.Failure("Invalid Event Date FROM value.");
                    statisticRequest.EventDateFrom = null;
                }
            }

            if (!statisticRequestModel.EventDateTo.IsNullOrEmpty(true))
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                var eventDateTo = statisticRequestModel.EventDateTo.GetDate(); // checked
                if (eventDateTo.Year < SuitSystem.Core.Constants.Years.MinDateYear ||
                    eventDateTo.Year > SuitSystem.Core.Constants.Years.MaxDateYear)
                {
                    alert = Alert.Failure("Invalid Event Date TO value.");
                    statisticRequest.EventDateTo = null;
                }
            }

            response = DisplayWithMessage(statisticRequest, selectedJurisdictions);
            response.Alert = alert;
            if (string.IsNullOrEmpty(response.Alert.Type) && !response.HasResults)
            {
                response.Alert = Alert.Warning("No matches for the selected options.", 422);
            }

            return response;
        }

        private StatisticResponseModel DisplayWithMessage(StatisticRequest statisticRequest, IReadOnlyCollection<Jurisdiction> selectedJurisdictions)
        {
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var suitDetailResults = _mediator.Send(new GetSuitStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.SuitDetails, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
            var suitSummaryResults = _mediator.Send(new GetSuitStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.SuitSummary, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
            var bankruptcyDocumentsResults = _mediator.Send(new GetBankruptcyStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.BankruptcyDocumentDetails, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
            var bankruptcyStatusResults = _mediator.Send(new GetBankruptcyStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.BankruptcyStatusDetails, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
            var bankruptcySummaryResults = _mediator.Send(new GetBankruptcyStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.BankruptcySummary, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
            var massMailSummaryResults = _mediator.Send(new GetMassMailSummaryStatistics.Request(statisticRequest, StatisticReportSystemGranularityType.MassMailSummary, selectedJurisdictions)).Result;
            var massMailDetailResults = _mediator.Send(new GetMassMailDetailStatistics.Request(statisticRequest, StatisticReportSystemGranularityType.MassMailDetails, selectedJurisdictions)).Result;

            var (saleStatisticResults, resaleStatisticResults) = _mediator.Send(new GetSaleStatistics.Request(statisticRequest, selectedJurisdictions)).Result;

            var massMailSummary = _mediator.Send(new GetMassMailSummaryResults.Request(massMailSummaryResults, statisticRequest.StatisticReportGranularityType)).Result;
            var massMailDetail = _mediator.Send(new GetMassMailDetailResults.Request(massMailDetailResults, statisticRequest.StatisticReportGranularityType)).Result;
            var response = new StatisticResponseModel
            {
                SuitStatisticResultsDetail = _mediator.Send(new GetSuitStatisticDetails.Request(statisticRequest, suitDetailResults, jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                SuitStatisticResultsSummary = _mediator.Send(new GetSuitStatisticsSummary.Request(statisticRequest, suitSummaryResults, jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                BankruptcyStatisticResultsSummary = _mediator.Send(new GetBankruptcyStatisticsSummary.Request(statisticRequest, bankruptcySummaryResults, jurisdictionCache, subjurisdictionCache)).Result.OrderBy(x => x.DisplayOrderNumber).ToList(),
                BankruptcyStatusStatisticResultsDetail = _mediator.Send(new GetBankruptcyStatusStatistics.Request(statisticRequest, bankruptcyStatusResults, jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                BankruptcyDocumentStatisticResultsDetail = _mediator.Send(new GetBankruptcyDocumentStatistics.Request(statisticRequest, bankruptcyDocumentsResults, jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                SaleStatisticResultsSummary = _mediator.Send(new GetSaleStatisticsSummary.Request(saleStatisticResults.ToList(), jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                ReSaleStatisticResultsSummary = _mediator.Send(new GetReSaleStatisticsSummary.Request(resaleStatisticResults.ToList(), jurisdictionCache, subjurisdictionCache)).Result.ToList(),
                MassMailStatisticResultsSummary = new MassMailStatisticsModel
                {
                    MassMailStatisticResults = massMailSummary,
                    HasStats = massMailSummary.Values.Any()
                },
                MassMailStatisticResultsDetail = new MassMailStatisticsModel
                {
                    MassMailStatisticResults = massMailDetail,
                    HasStats = massMailDetail.Values.Any()
                }
            };
            response.HasResults = response.SuitStatisticResultsDetail.Any()
                                  || response.SuitStatisticResultsSummary.Any()
                                  || response.BankruptcyStatisticResultsSummary.Any()
                                  || response.BankruptcyStatusStatisticResultsDetail.Any()
                                  || response.BankruptcyDocumentStatisticResultsDetail.Any()
                                  || response.SaleStatisticResultsSummary.Any()
                                  || response.ReSaleStatisticResultsSummary.Any()
                                  || response.MassMailStatisticResultsSummary.HasStats
                                  || response.MassMailStatisticResultsDetail.HasStats;
            return response;
        }

        protected override StatisticResponseModel Handle(Request request)
        {
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StatisticResponseModel>
        {
            public Request(StatisticRequestComponentModel statisticRequestModel)
            {
                Model = statisticRequestModel;
            }

            public StatisticRequestComponentModel Model { get; }
        }
    }
}