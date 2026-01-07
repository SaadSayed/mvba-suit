using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToCoPlaintiffTaxSummaryForTemplates : RequestHandler<ConvertToCoPlaintiffTaxSummaryForTemplates.Request, IEnumerable<CoPlaintiffTaxSummaryModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToCoPlaintiffTaxSummaryForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}


		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<CoPlaintiffTaxSummaryModelForTemplates>>
		{
			public IEnumerable<Tract> Source { get; }
			public DocumentType DocumentType { get; }

			public Request(IEnumerable<Tract> source, DocumentType documentType)
			{
				Source = source;
				DocumentType = documentType;
			}
		}

		public IEnumerable<CoPlaintiffTaxSummaryModelForTemplates> Convert(IEnumerable<Tract> source, DocumentType documentType)
		{
			return source
				.SelectMany(x => x.TractCoPlaintiffs)
				.Where(x => documentType.AddCoPlaintiffs(x.CommonCoPlaintiff))
				.GroupBy(x => x.CommonCoPlaintiff)
				.Select(Convert)
				.Where(x => x.TotalAmountDue > 0);
		}

		private CoPlaintiffTaxSummaryModelForTemplates Convert(IGrouping<CommonCoPlaintiff, TractCoPlaintiff> coPlaintiffs)
		{
			var commonCoPlaintiff = coPlaintiffs.Key;
			var totalAmountDue = coPlaintiffs.Sum(tractCoPlaintiff => tractCoPlaintiff.TractCoPlaintiffAmounts
				.Sum(tr => tr.CurrentTotalDue));
			return _mediator.Send(new ConvertToJurisdictionTaxSummaryModelForTemplates.Request(commonCoPlaintiff.Name, commonCoPlaintiff.Address, totalAmountDue)).Result
				.MapTo<CoPlaintiffTaxSummaryModelForTemplates>();
		}

		protected override IEnumerable<CoPlaintiffTaxSummaryModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.DocumentType);
		}
	}
}