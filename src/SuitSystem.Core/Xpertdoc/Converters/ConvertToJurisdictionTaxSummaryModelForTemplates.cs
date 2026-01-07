using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Collections;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

using Party = SuitSystem.Core.Domain.Party;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToJurisdictionTaxSummaryModelForTemplatesList : RequestHandler<ConvertToJurisdictionTaxSummaryModelForTemplatesList.Request, IList<JurisdictionTaxSummaryModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToJurisdictionTaxSummaryModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<JurisdictionTaxSummaryModelForTemplates>>
		{
			public IList<Tract> Source { get; }
			public int? TaxYearToBeExcluded { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public DocumentType DocumentType { get; }

			public Request([NotNull] IList<Tract> source, int? taxYearToBeExcluded, [NotNull] TaxRecordSource taxRecordSource, DocumentType documentType)
			{
				Source = source;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				TaxRecordSource = taxRecordSource;
				DocumentType = documentType;
			}
		}

		public IEnumerable<JurisdictionTaxSummaryModelForTemplates> Convert(IList<Tract> source, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, DocumentType documentType)
		{
			var intervenors = source.Any() ? source.First().Case.Intervenors : new ReadOnlyList<Party>(new List<Party>());
			foreach (var jurisdictionGroup in source.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).GroupBy(x => x.Jurisdiction).OrderBy(x => x.Key.DisplayOrderNumber))
			{
				var jurisdiction = jurisdictionGroup.Key;
				var totalAmountDue = jurisdictionGroup.Sum(tractPropertyAccount => _mediator.Send(new FilterTaxRecordsForDocument.Request(taxRecordSource.GetTaxRecords(tractPropertyAccount).ToList(), taxYearToBeExcluded, intervenors, documentType)).Result
					.Sum(tr => tr.CalculatedAmounts.CurrentMonth.TotalDue));
				if (totalAmountDue == 0)
				{
					continue;
				}
				var summary = _mediator.Send(new ConvertToJurisdictionTaxSummaryModelForTemplates.Request(jurisdiction.ContractLongName, jurisdiction.MailingAddress ?? new Address(), totalAmountDue)).Result;
				if (jurisdiction.SubjurisdictionsArePlaintiffs)
				{
					var propertyAccounts = jurisdictionGroup.ToList();
					var parties = _mediator.Send(new ConvertToParties.Request(propertyAccounts)).Result;
					var partyNames = parties.Select(party => party.Name).ToList().CombineAsEnglishSentence();
					summary.Name = partyNames;
				}
				yield return summary;
			}
		}

		protected override IList<JurisdictionTaxSummaryModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.TaxYearToBeExcluded, request.TaxRecordSource, request.DocumentType).ToList();
		}
	}

	[UsedImplicitly]
	public sealed class ConvertToJurisdictionTaxSummaryModelForTemplates : RequestHandler<ConvertToJurisdictionTaxSummaryModelForTemplates.Request, JurisdictionTaxSummaryModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToJurisdictionTaxSummaryModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<JurisdictionTaxSummaryModelForTemplates>
		{
			public string Name { get; }
			public Address MailingAddress { get; }
			public decimal TotalAmountDue { get; }

			public Request([NotNull] string name, [NotNull] Address mailingAddress, decimal totalAmountDue)
			{
				Name = name;
				MailingAddress = mailingAddress;
				TotalAmountDue = totalAmountDue;
			}
		}

		private JurisdictionTaxSummaryModelForTemplates Populate(string name, Address mailingAddress, decimal totalAmountDue)
		{
			return new JurisdictionTaxSummaryModelForTemplates
			{
				Name = name,
				MailingAddress = _mediator.ToContactDetails(mailingAddress).FormatUsingSeparator(", "),
				TotalAmountDue = totalAmountDue
			};
		}

		protected override JurisdictionTaxSummaryModelForTemplates Handle(Request request)
		{
			return Populate(request.Name, request.MailingAddress, request.TotalAmountDue);
		}
	}
}