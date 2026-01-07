using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Model;

using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToIntervenorTaxRecordSummaryModelForTemplatesList : RequestHandler<ConvertToIntervenorTaxRecordSummaryModelForTemplatesList.Request, List<IntervenorTaxRecordSummaryModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToIntervenorTaxRecordSummaryModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<List<IntervenorTaxRecordSummaryModelForTemplates>>
		{
			public IEnumerable<Tract> Source { get; }

			public Request(IEnumerable<Tract> source)
			{
				Source = source;
			}
		}

		private List<IntervenorTaxRecordSummaryModelForTemplates> Convert(IEnumerable<Tract> source)
		{
			var taxRecordSummaries = source
				.SelectMany(tract => tract.NonMvbaClients)
				.Select(x => _mediator.Send(new ConvertToTaxRecordSummaryModelForTemplates.Request(x)).Result)
				.GroupBy(x => x.Name)
				.Select(x => Merge(x.Key, x.ToList()))
				.ToList();
			return taxRecordSummaries;
		}

		[NotNull]
		private static IntervenorTaxRecordSummaryModelForTemplates Merge([NotNull] string name, [NotNull] IList<PlaintiffTaxRecordSummaryModelForTemplates> tracts)
		{
			var taxAmount = tracts.Sum(x => x.TotalAmountDue);
			var taxAmountNext = tracts.Sum(x => x.TotalNextAmountDue);
			if (tracts.Any(x => !x.TotalAmountDue.HasValue))
			{
				taxAmount = null;
			}
			var allHaveTaxesDue = tracts.All(x=>!x.AmountNotProvided);
			var taxRecordSummary = new IntervenorTaxRecordSummaryModelForTemplates
			{
					                       Name = name,
					                       TotalAmountDue = taxAmount,
					                       TotalNextAmountDue = taxAmountNext,
					                       AllIntervenorsHaveTaxesDue = allHaveTaxesDue,
										   AmountNotProvided = tracts.Any(x=>x.AmountNotProvided),
										   NoTaxesDue = tracts.Any(x=>x.NoTaxesDue)
				                       };
			return taxRecordSummary;
		}

		protected override List<IntervenorTaxRecordSummaryModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}