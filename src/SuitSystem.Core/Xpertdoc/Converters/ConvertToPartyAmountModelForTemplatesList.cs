using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPartyAmountModelForTemplatesList : RequestHandler<ConvertToPartyAmountModelForTemplatesList.Request, IList<PartyAmountModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToPartyAmountModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<PartyAmountModelForTemplates>>
		{
			[CanBeNull]
			public IList<IntervenorTaxRecordSummaryModelForTemplates> IntervenorTaxRecordSummaries { get; }
			[CanBeNull]
			public IList<CoPlaintiffTaxRecordSummaryModelForTemplates> CoPlaintiffTaxRecordSummaryModelForTemplatesList { get; }
			[CanBeNull]
			public IList<PlaintiffTaxRecordSummaryModelForTemplates> PlaintiffTaxRecordSummaries { get; }

			public Request([NotNull] IList<PlaintiffTaxRecordSummaryModelForTemplates> plaintiffTaxRecordSummaries)
			{
				PlaintiffTaxRecordSummaries = plaintiffTaxRecordSummaries;
			}
			public Request([NotNull] IList<IntervenorTaxRecordSummaryModelForTemplates> intervenorTaxRecordSummaries)
			{
				IntervenorTaxRecordSummaries = intervenorTaxRecordSummaries;
			}
			public Request([NotNull] IList<CoPlaintiffTaxRecordSummaryModelForTemplates> coPlaintiffTaxRecordSummaryModelForTemplatesList)
			{
				CoPlaintiffTaxRecordSummaryModelForTemplatesList = coPlaintiffTaxRecordSummaryModelForTemplatesList;
			}
		}

		private IList<PartyAmountModelForTemplates> ConvertAll(IEnumerable<PlaintiffTaxRecordSummaryModelForTemplates> plaintiffTaxRecordSummaries)
		{
			var partyAmounts = plaintiffTaxRecordSummaries
				.Select(x=>_mediator.Send(new ConvertToPartyAmountModelForTemplates.Request(x)).Result)
				.ToList();
			return partyAmounts;
		}

		private IList<PartyAmountModelForTemplates> ConvertAll(IEnumerable<IntervenorTaxRecordSummaryModelForTemplates> intervenorTaxRecordSummaries)
		{
			var partyAmounts = intervenorTaxRecordSummaries
				.Select(x=>_mediator.Send(new ConvertToPartyAmountModelForTemplates.Request(x)).Result)
				.ToList();
			return partyAmounts;
		}

		private IList<PartyAmountModelForTemplates> ConvertAll(IEnumerable<CoPlaintiffTaxRecordSummaryModelForTemplates> taxRecordSummaries)
		{
			var partyAmounts = taxRecordSummaries
				.Select(x=>_mediator.Send(new ConvertToPartyAmountModelForTemplates.Request(x)).Result)
				.ToList();
			return partyAmounts;
		}

		protected override IList<PartyAmountModelForTemplates> Handle(Request request)
		{
			if (!(request.PlaintiffTaxRecordSummaries is null))
			{
				return ConvertAll(request.PlaintiffTaxRecordSummaries);
			}
			if (!(request.IntervenorTaxRecordSummaries is null))
			{
				return ConvertAll(request.IntervenorTaxRecordSummaries);
			}

			return ConvertAll(request.CoPlaintiffTaxRecordSummaryModelForTemplatesList);
		}
	}
}