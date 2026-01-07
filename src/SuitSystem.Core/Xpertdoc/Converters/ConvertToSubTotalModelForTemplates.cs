using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{

	[UsedImplicitly]
	public sealed class ConvertToSubTotalModelForTemplates : RequestHandler<ConvertToSubTotalModelForTemplates.Request, TaxYearSubTotalModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToSubTotalModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TaxYearSubTotalModelForTemplates>
		{
			[NotNull]
			public IList<IBankruptcyTaxRecord> Source { get; }

			public Request([NotNull] IList<IBankruptcyTaxRecord> source)
			{
				Source = source;
			}
		}

		private TaxYearSubTotalModelForTemplates Convert(IList<IBankruptcyTaxRecord> source)
		{
			if (source.Any())
			{
				var subTotal = new TaxYearSubTotalModelForTemplates
					               {
						               SuitFees = source.Sum(x => x.SuitFee).RoundUpToNearestPenny(),
						               CollectionFees = source.Sum(x => x.CollectionFee).RoundUpToNearestPenny(),
						               BaseTax = source.Sum(x => x.BaseTax).RoundUpToNearestPenny(),
						               DueDate = source.First().DueDate,
						               PenaltyAndInterest = source.Sum(x => x.PenaltyDue + x.InterestDue).RoundUpToNearestPenny(),
						               TotalAmountDue = source.Sum(x => x.CurrentTotalDue).RoundUpToNearestPenny(),
						               HasEstimatedTaxes = source.Any(x => x.IsEstimate)
					               };
				return subTotal;
			}
			return new TaxYearSubTotalModelForTemplates
				       {
					       DueDate = _mediator.CurrentDateTime().Date
				       };
		}

		protected override TaxYearSubTotalModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}