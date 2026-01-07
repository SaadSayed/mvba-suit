using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GenerateTrendsWordReport : RequestHandler<GenerateTrendsWordReport.Request, FileDownloadInfo>
	{
		public const string SessionKey = nameof(GenerateTrendsWordReport);

		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public GenerateTrendsWordReport(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<FileDownloadInfo>
		{
			public Request(string jurisdictionKey)
			{
				JurisdictionKey = jurisdictionKey;
			}
			public Request(Jurisdiction jurisdiction)
			{
				Jurisdiction = jurisdiction;
			}

			public Jurisdiction Jurisdiction { get; }
			public string JurisdictionKey { get; }
		}

		private FileDownloadInfo Generate(Jurisdiction jurisdiction)
		{
			
			var trendInfo = _mediator.Send(new GetTrendInfoForJurisdiction.Request(jurisdiction)).Result
				.OrderBy(x => x.StartDate)
				.ToList();

			var requestedByUser = _mediator.CurrentUser();
			var currentDateTime = _mediator.CurrentDateTime();
			var outputFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, requestedByUser.LoginName.Replace(": ", ".") + "." + currentDateTime.ToString("yyyyMMdd.HHmmss") + ".TrendReport.docx");
			var templateData = new TrendReportTemplateData
			{
				JurisdictionName = jurisdiction.ContractSortName,
				ReportDate = currentDateTime.DisplayAs_9_23_1976(),
				ReportEndDate = GetTrendInfoForJurisdiction.GetDateRanges(currentDateTime).Select(x=>x.Item2).Max().DisplayAs_9_23_1976(),
				TrendInfo = trendInfo,
				ChartCategories = new[]
				{
					"Suits & Tax Warrants",
					"Suit/Warrant Properties",
					"Judgments",
					"Judgment Properties",
					"Properties Posted",
					"Properties Sold"
				}.Reverse().ToArray(),  //  <<============== Reverse so it displays in the above order in the template
				ChartSeriesLabels = trendInfo.Select(x => x.DateRange)
					.Reverse().ToArray()  //  <<============== Reverse so it displays newest to oldest (left to right, top to bottom) in the template
			};

			var suitsCounts = trendInfo.Select(x => x.SuitsAndWarrantsItems).ToArray();
			var suitsProperties = trendInfo.Select(x => x.SuitsAndWarrantsProperties).ToArray();
			var judgmentCounts = trendInfo.Select(x => x.JudgmentsItems).ToArray();
			var judgmentProperties = trendInfo.Select(x => x.JudgmentsProperties).ToArray();
			var posted = trendInfo.Select(x => x.TaxSalesPosted).ToArray();
			var sold = trendInfo.Select(x => x.TaxSalesSold).ToArray();

			for (var i = 3; i >= 0; i--)
			{
				var series = new double[]
				{
					suitsCounts[i],
					suitsProperties[i],
					judgmentCounts[i],
					judgmentProperties[i],
					posted[i],
					sold[i]
				}.Reverse().ToArray();  //  <<============== Reverse so it displays in the above order in the template
				templateData.ChartSeriesData.Add(series);
			}

			var notification = _mediator.Send(new QueueTemplateGeneration.Request(templateData, "TrendReport", "Trent report", outputFilePath, requestedByUser, true)).Result;
			if (!notification.IsValid)
			{
				throw new Exception(notification.ToString());
			}

			// ReSharper disable once StringLiteralTypo
			var fileDownloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Docx.MimeType, "Trend Report for " + jurisdiction.Key + " " + currentDateTime.DisplayAs_19760923_UNDERSCORE_211532() + ".docx");
			return fileDownloadInfo;
		}

		protected override FileDownloadInfo Handle(Request request)
		{
			if (!(request.Jurisdiction is null))
			{
				return Generate(request.Jurisdiction);
			}
			var jurisdiction = _mediator.GetJurisdiction(request.JurisdictionKey);
			return Generate(jurisdiction);
		}
	}
}
