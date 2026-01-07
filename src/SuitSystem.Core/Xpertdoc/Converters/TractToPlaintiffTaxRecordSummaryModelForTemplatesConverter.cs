using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Party = SuitSystem.Core.Domain.Party;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	public interface ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter
	{
		[NotNull]
		IList<PlaintiffTaxRecordSummaryModelForTemplates> Convert([NotNull] IList<Tract> source, [NotNull] TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType);
	}

	[UsedImplicitly]
	public class TractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter : ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public TractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public IList<PlaintiffTaxRecordSummaryModelForTemplates> Convert(IList<Tract> source, TaxRecordSource taxRecordSource, int? taxYearToBeExcluded, DocumentType documentType)
		{
			var intervenors = source.Any() ? source.First().Case.Intervenors : new ReadOnlyList<Party>(new List<Party>());

			var tractPropertyAccounts = source.SelectMany(tract => TractPropertyAccountFilter.Active.GetFrom(tract)).Distinct().ToList();
			var taxRecords = tractPropertyAccounts.SelectMany(propertyAccount => _mediator.Send(new FilterTaxRecordsForDocument.Request(taxRecordSource.GetTaxRecords(propertyAccount).ToList(), taxYearToBeExcluded, intervenors, documentType)).Result).ToList();
			return _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(taxRecords.Distinct().ToList())).Result;
		}
	}
}