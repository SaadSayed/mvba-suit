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
	public sealed class GetSaleStatisticsSummary : RequestHandler<GetSaleStatisticsSummary.Request, IEnumerable<StatisticResultsModel>>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<StatisticResultsModel>>
		{
			public IList<SaleStatisticDto> SaleStatisticResults { get; }
			public JurisdictionCache JurisdictionCache { get; }
			public SubjurisdictionCache SubjurisdictionCache { get; }

			public Request(IList<SaleStatisticDto> saleStatisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
			{
				SaleStatisticResults = saleStatisticResults;
				JurisdictionCache = jurisdictionCache;
				SubjurisdictionCache = subjurisdictionCache;
			}
		}

		private static IEnumerable<StatisticResultsModel> Get(IList<SaleStatisticDto> saleStatisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			if (!saleStatisticResults.Any())
			{
				return new List<StatisticResultsModel>();
			}

			var statisticResultsModel = new StatisticResultsModel
			{
				Values = saleStatisticResults
                    .Select(x => GetSaleStatisticDtoDisplayModel(jurisdictionCache, subjurisdictionCache, x))
                    .Select(x => new List<string>
				    {
					    x.PrimaryCounty,
					    x.JurisdictionName,
					    x.SubjurisdictionName,
					    x.EventDate,
					    x.NumberOfPropertiesPosted,
					    x.NumberOfPropertiesWithdrawn,
					    x.NumberOfPropertiesSold,
					    x.NumberOfPropertiesBidInTrust,
					    x.NumberOfPropertiesStillPending,
					    x.BaseTax,
					    x.TotalDue,
					    x.PurchasePrice
				    })
                    .ToList(),
				Keys = new List<string>
				{
					"Primary County",
					"Jurisdiction",
					"Subjurisdiction",
					"Event Date",
					"Posted",
					"Withdrawn",
					"Sold",
					"Bid in Trust",
					"Pending",
					"Base Tax",
					"Total Due",
					"Purchase Price"
				}
			};
			return new List<StatisticResultsModel>
			{
				statisticResultsModel
			};
		}

        private static SaleStatisticDtoDisplayModel GetSaleStatisticDtoDisplayModel(JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache, SaleStatisticDto x)
        {
            return new SaleStatisticDtoDisplayModel
            {
                PrimaryCounty = jurisdictionCache.Get(x.JurisdictionCode).County.Name,
                JurisdictionName = jurisdictionCache.Get(x.JurisdictionCode).ContractSortName,
                SubjurisdictionName = string.IsNullOrEmpty(x.SubjurisdictionCode) ? "" : subjurisdictionCache.TryGet(Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode))?.ContractSortName ?? "",
                EventDate = x.DateOfSale.DisplayAs_9_23_1976(),
                NumberOfPropertiesPosted = x.NumberOfPropertiesPosted.ToString(),
                NumberOfPropertiesWithdrawn = x.NumberOfPropertiesWithdrawn.ToString(),
                NumberOfPropertiesSold = x.NumberOfPropertiesSold.ToString(),
                NumberOfPropertiesBidInTrust = x.NumberOfPropertiesBidInTrust.ToString(),
                NumberOfPropertiesStillPending = x.NumberOfPropertiesStillPending.ToString(),
                BaseTax = x.BaseTax.FormatAsDollarValue(),
                TotalDue = x.TotalDue.FormatAsDollarValue(),
                PurchasePrice = x.PurchasePrice.FormatAsDollarValue()
            };
        }

        protected override IEnumerable<StatisticResultsModel> Handle(Request request)
		{
			return Get(request.SaleStatisticResults, request.JurisdictionCache, request.SubjurisdictionCache);
		}
	}
}