using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToSubjurisdictionSubtotalList : RequestHandler<ConvertToSubjurisdictionSubtotalList.Request, IList<TaxYearSubTotalModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public ConvertToSubjurisdictionSubtotalList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IList<TaxYearSubTotalModelForTemplates>>
		{
			public IEnumerable<IConvertibleToTaxRecordDto> Source { get; }

			public Request(IEnumerable<IConvertibleToTaxRecordDto> source)
			{
				Source = source;
			}
		}

		private IList<TaxYearSubTotalModelForTemplates> Convert(IEnumerable<IConvertibleToTaxRecordDto> source)
		{
			var subTotals = source
				.GroupBy(x => x.Subjurisdiction)
				.OrderBy(x => x.Key.DisplayOrderNumber)
				.Select(x => _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplates.Request(x.ToList())).Result)
				.ToList();

			if (subTotals.Any())
			{
				var total = subTotals.Last();
				total.IsLastSubTotal = true;
			}
			return subTotals;
		}

		protected override IList<TaxYearSubTotalModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}