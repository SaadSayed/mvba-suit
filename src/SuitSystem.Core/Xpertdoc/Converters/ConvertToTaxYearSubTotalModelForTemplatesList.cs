using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxYearSubTotalModelForTemplatesList : RequestHandler<ConvertToTaxYearSubTotalModelForTemplatesList.Request, IList<TaxYearSubTotalModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTaxYearSubTotalModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IList<TaxYearSubTotalModelForTemplates>>
		{
			public IEnumerable<CalculatedTaxRecordModel> CalculatedTaxRecords { get; }
			public IEnumerable<IConvertibleToTaxRecordDto> JudgmentTaxRecords { get; }
			public IEnumerable<IBankruptcyTaxRecord> BankruptcyTaxRecords { get; }

			public Request(IEnumerable<IBankruptcyTaxRecord> bankruptcyTaxRecords)
			{
				BankruptcyTaxRecords = bankruptcyTaxRecords;
			}
			public Request(IEnumerable<IConvertibleToTaxRecordDto> judgmentTaxRecords)
			{
				JudgmentTaxRecords = judgmentTaxRecords;
			}
			public Request(IEnumerable<CalculatedTaxRecordModel> calculatedTaxRecords)
			{
				CalculatedTaxRecords = calculatedTaxRecords;
			}
		}

		private IList<TaxYearSubTotalModelForTemplates> Convert(IEnumerable<IBankruptcyTaxRecord> source)
		{
			var taxYearSubTotals = source
				.GroupBy(x => x.TaxYear)
				.OrderBy(x => x.Key)
				.Select(x => _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplates.Request(x.ToList())).Result)
				.ToList();

			if (taxYearSubTotals.Any())
			{
				var total = taxYearSubTotals.Last();
				total.IsLastSubTotal = true;
			}
			return taxYearSubTotals;
		}

		private IList<TaxYearSubTotalModelForTemplates> Convert(IEnumerable<IConvertibleToTaxRecordDto> source)
		{
			var taxYearSubTotals = source
				.GroupBy(x => x.TaxYear)
				.OrderBy(x => x.Key)
				.Select(x => _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplates.Request(x.ToList())).Result)
				.ToList();

			if (taxYearSubTotals.Any())
			{
				var total = taxYearSubTotals.Last();
				total.IsLastSubTotal = true;
			}
			return taxYearSubTotals;
		}

		private IList<TaxYearSubTotalModelForTemplates> Convert(IEnumerable<CalculatedTaxRecordModel> source)
		{
			var taxYearSubTotals = source
				.GroupBy(x => x.TaxYear)
				.OrderBy(x => x.Key)
				.Select(x => _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplates.Request(x.ToList())).Result)
				.ToList();

			if (taxYearSubTotals.Any())
			{
				var total = taxYearSubTotals.Last();
				total.IsLastSubTotal = true;
			}
			return taxYearSubTotals;
		}

		protected override IList<TaxYearSubTotalModelForTemplates> Handle(Request request)
		{
			if (!(request.BankruptcyTaxRecords is null))
			{
				return Convert(request.BankruptcyTaxRecords);
			}
			if (!(request.CalculatedTaxRecords is null))
			{
				return Convert(request.CalculatedTaxRecords);
			}

			return Convert(request.JudgmentTaxRecords);
		}
	}
}