using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.SummaryReport;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class EnqueueGenerateSummaryReportRequestAndWait : RequestHandler<EnqueueGenerateSummaryReportRequestAndWait.Request, string>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public EnqueueGenerateSummaryReportRequestAndWait(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<string>
		{
			public DateTime? EventDateFrom { get; }
			public DateTime? EventDateTo { get; }
			public IReadOnlyCollection<int> JurisdictionsIds { get; }

			public Request(DateTime? eventDateFrom, DateTime? eventDateTo, [NotNull] IReadOnlyCollection<int> jurisdictionsIds)
			{
				EventDateFrom = eventDateFrom;
				EventDateTo = eventDateTo;
				JurisdictionsIds = jurisdictionsIds;
			}
		}

		private string Enqueue(DateTime? eventDateFrom, DateTime? eventDateTo, IReadOnlyCollection<int> jurisdictionsIds)
		{
			var tempFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, "impact_download_summary_report_" + Guid.NewGuid() + ".tmp");

			var message = new GenerateSummaryReportAsync.Request
			{
				EventDateFrom = eventDateFrom,
				EventDateTo = eventDateTo,
				JurisdictionIds = jurisdictionsIds,
				OutputFileName = tempFilePath
			};
			_mediator.SendAsync(message);

			var result = _mediator.Send(new WaitForFileGenerationToComplete.Request("Summary report", tempFilePath, TimeSpan.FromMinutes(5))).Result;
			if (!result.IsValid)
			{
				throw new Exception(result.ToString());
			}
			return tempFilePath;
		}

		protected override string Handle(Request request)
		{
			return Enqueue(request.EventDateFrom, request.EventDateTo, request.JurisdictionsIds);
		}
	}
}