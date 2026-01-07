using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.YearTotalsReport;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[UsedImplicitly]
	public sealed class ConvertToYearTotalsPageDataList : RequestHandler<ConvertToYearTotalsPageDataList.Request, IList<YearTotalsPageData>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToYearTotalsPageDataList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IList<YearTotalsPageData>>
		{
			[NotNull]
			public IEnumerable<YearTotalClient> Source { get; }

			public Request([NotNull] IEnumerable<YearTotalClient> source)
			{
				Source = source;
			}
		}

		private IEnumerable<YearTotalsPageData> Convert(IEnumerable<YearTotalClient> source)
		{
			return source.Select(x => _mediator.Send(new ConvertToYearTotalsPageData.Request(x)).Result);
		}

		protected override IList<YearTotalsPageData> Handle(Request request)
		{
			return Convert(request.Source).ToList();
		}
	}
}