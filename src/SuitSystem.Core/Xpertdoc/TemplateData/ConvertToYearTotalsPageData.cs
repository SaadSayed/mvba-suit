using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Service.BTotalsReport;
using SuitSystem.Core.Service.YearTotalsReport;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToYearTotalsPageData : RequestHandler<ConvertToYearTotalsPageData.Request, YearTotalsPageData>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToYearTotalsPageData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<YearTotalsPageData>
		{
			[NotNull]
			public YearTotalClient Source { get; }

			public Request([NotNull] YearTotalClient source)
			{
				Source = source;
			}
		}

		private YearTotalsPageData Convert(YearTotalClient source)
		{
			var yearTotalsPageData = new YearTotalsPageData
			{
				ClientName = source.JurisdictionName,
				SubjurisdictionName = source.SubjurisdictionName,
				Summary = ConvertToYearTotal(source.Total),
				YearTotals = ConvertToYearTotalList(source.YearTotals).ToList(),
				BreakDownPages = source.BreakDownTotals.ConvertIfNotNull(x => _mediator.Send(new ConvertToBreakDownPageDataList.Request(x)).Result, new List<BreakDownPageData>()).ToList()
			};
			return yearTotalsPageData;
		}

		private static IEnumerable<YearTotal> ConvertToYearTotalList(IEnumerable<YearTotalDetail> source)
		{
			return source.Select(ConvertToYearTotal);
		}

		private static YearTotal ConvertToYearTotal(YearTotalDetail source)
		{
			var yearTotal = new YearTotal
			{
				Cancelled = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.Cancelled),
				Outstanding = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.Outstanding),
				OutstandingReal = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.OutstandingReal),
				OutstandingPersonal = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.OutstandingPersonal),
				OutstandingMineral = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.OutstandingMineral),
				Paid = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.Paid),
				Percentages = ConvertPercentages(source),
				TaxYear = source.TaxYear,
				TotalTaxStatistics = ConvertToYearTotalToTaxStatistics(source, TaxStatisticsType.Total)
			};
			return yearTotal;
		}

		private static TaxStatistics ConvertToYearTotalToTaxStatistics(YearTotalDetail source, TaxStatisticsType taxStatisticsType)
		{
			return new TaxStatistics
			{
				BaseTax = taxStatisticsType.BaseTax(source),
				ItemCount = taxStatisticsType.ItemCount(source),
				PropertyCount = taxStatisticsType.PropertyCount(source)
			};
		}

		private static Percentages ConvertPercentages(YearTotalDetail source)
		{
			return new Percentages
			{
				BaseTaxPaidOrCancelledPercentage = source.PaidOrCanceledBaseTaxPercentage,
				ItemsPaidOrCancelledPercentage = source.PaidOrCanceledTaxRecordCountPercentage,
				TotalBaseTaxOutstandingPercentage = source.OutstandingBaseTaxPercentage
			};
		}

		protected override YearTotalsPageData Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}