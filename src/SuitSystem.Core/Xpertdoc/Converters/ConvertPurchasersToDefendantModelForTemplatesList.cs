using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Case = SuitSystem.Core.Domain.Case;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertPurchasersToDefendantModelForTemplatesList : RequestHandler<ConvertPurchasersToDefendantModelForTemplatesList.Request, List<DefendantModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public ConvertPurchasersToDefendantModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<List<DefendantModelForTemplates>>
		{
			public IEnumerable<Defendant> Source { get; }
			public Case Case { get; }
			public SelectedData SelectedData { get; }
			public int? TaxYearToBeExcluded { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }

			public Request(IEnumerable<Defendant> source, Case @case, SelectedData selectedData, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, DocumentType documentType, IReadOnlyList<Tract> selectedTracts)
			{
				Source = source;
				Case = @case;
				SelectedData = selectedData;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				TaxRecordSource = taxRecordSource;
				DocumentType = documentType;
				SelectedTracts = selectedTracts;
			}
		}

		private List<DefendantModelForTemplates> Convert(IEnumerable<Defendant> source, Case @case, SelectedData selectedData, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, DocumentType documentType, IReadOnlyList<Tract> selectedTracts)
		{
			var defendants = source
				.Where(x => x.Capacity == Capacity.Purchaser)
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => _mediator.Send(new ConvertToDefendantModelForTemplates.Request(x, @case, selectedData, taxYearToBeExcluded, taxRecordSource, documentType, selectedTracts)).Result)
				.ToList();

			if (defendants.Any())
			{
				defendants.Last().AddPageBreak = false;
			}

			return defendants;
		}

		protected override List<DefendantModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.Case, request.SelectedData, request.TaxYearToBeExcluded, request.TaxRecordSource, request.DocumentType, request.SelectedTracts);
		}
	}
}