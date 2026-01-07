using System.Collections;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

using Party = SuitSystem.Core.Domain.Party;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList : RequestHandler<ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request, IList<PlaintiffTaxRecordSummaryModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<PlaintiffTaxRecordSummaryModelForTemplates>>
		{
			public IList<Tract> Tracts { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public int? TaxYearToBeExcluded { get; }
			public DocumentType DocumentType { get; }

			public Request([NotNull] IList<Tract> tracts, [NotNull] TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType = null)
			{
				Tracts = tracts;
				TaxRecordSource = taxRecordSource;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				DocumentType = documentType;
			}

			public Request([NotNull] IEnumerable<IConvertibleToTaxRecordDto> convertibleToTaxRecord)
			{
				ConvertibleToTaxRecord = convertibleToTaxRecord;
			}

			public IEnumerable<IConvertibleToTaxRecordDto> ConvertibleToTaxRecord { get; }
		}

		public IList<PlaintiffTaxRecordSummaryModelForTemplates> Build(IList<Tract> tracts, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType)
		{
			var taxRecords = tracts
				.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
				.SelectMany(x => taxRecordSource.GetTaxRecords(x))
				.Distinct()
				.ToList();
			taxRecords = _mediator.Send(new FilterTaxRecordsForDocument.Request(taxRecords, taxYearToBeExcluded, tracts.Any() ? tracts.First().Case.Intervenors : new ReadOnlyList<Party>(new List<Party>()), documentType)).Result
				.ToList();

			var plaintiffOrderNumbers = tracts.Any() 
				? tracts.First().Case.Plaintiffs
					.Select(x=>new{Name= !(x.ClientSubjurisdiction is null) ? new PlaintiffNamingInfo(x.ClientSubjurisdiction).GetPlaintiffName() : x.Name , x.DisplayOrderNumber})
					.GroupBy(x=>x.Name)
					.Select(x=>x.First())
					.ToDictionary(x => x.Name, x => x.DisplayOrderNumber)
				: new Dictionary<string, int>();

			var converted = taxRecords
				.Select(x => new
					             {
						             TaxRecord = x,
						             PlaintiffName = new PlaintiffNamingInfo(x.Subjurisdiction).GetPlaintiffName()
					             })
				.GroupBy(x => x.PlaintiffName)
				.Select(x => _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplates.Request(x.Key, x.Select(y => y.TaxRecord).ToList())).Result)
				.ToList();
			converted = converted
				.OrderBy(x => plaintiffOrderNumbers.TryGetValue(x.Name, out var number) ? number : 0)
				.ToList();
			return converted;
		}

		private IList<PlaintiffTaxRecordSummaryModelForTemplates> Build(IEnumerable<Tract> tracts, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded)
		{
			var taxRecords = tracts
				.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
				.SelectMany(x => taxRecordSource.GetTaxRecords(x))
				.Distinct()
				.Where(y => y.TaxYear != (taxYearToBeExcluded ?? 0))
				.ToList();

			var converted = taxRecords
				.Select(x => new
				{
					TaxRecord = x,
					PlaintiffName = new PlaintiffNamingInfo(x.Subjurisdiction).GetPlaintiffName()
				})
				.GroupBy(x => x.PlaintiffName)
				.Select(x => _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplates.Request(x.Key, x.Select(y => y.TaxRecord).ToList())).Result)
				.ToList();
			return converted;
		}

		public IList<PlaintiffTaxRecordSummaryModelForTemplates> Convert(IEnumerable<IConvertibleToTaxRecordDto> source)
		{
			var groupBy = source.GroupBy(x => !(x.Subjurisdiction.Entity is null) ? x.Subjurisdiction.Entity.ContractLongName : x.Subjurisdiction.SuitName);
			var orderBy = groupBy.OrderBy(x => x.First().Subjurisdiction.DisplayOrderNumber);
			var taxRecordSummaries = orderBy.ConvertAll(x => _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplates.Request(x.Key, x.ToList())).Result).ToList();
			return taxRecordSummaries;
		}

		protected override IList<PlaintiffTaxRecordSummaryModelForTemplates> Handle(Request request)
		{
			if (!(request.ConvertibleToTaxRecord is null))
			{
				return Convert(request.ConvertibleToTaxRecord);
			}

			if (request.DocumentType is null)
			{
				return Build(request.Tracts, request.TaxRecordSource, request.TaxYearToBeExcluded);
			}
			return Build(request.Tracts, request.TaxRecordSource, request.TaxYearToBeExcluded, request.DocumentType);
		}
	}
}