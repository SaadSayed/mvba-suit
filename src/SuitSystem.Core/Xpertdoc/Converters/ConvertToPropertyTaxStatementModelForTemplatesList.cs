using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPropertyTaxStatementModelForTemplatesList : RequestHandler<ConvertToPropertyTaxStatementModelForTemplatesList.Request, IList<PropertyTaxStatementModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToPropertyTaxStatementModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IList<PropertyTaxStatementModelForTemplates>>
		{
			[NotNull]
			public IEnumerable<TractPropertyAccount> Source { get; }
			public bool CreateTaxStatement { get; }
			public int? TaxYearToBeExcluded { get; }
			[NotNull]
			public TaxRecordSource TaxRecordSource { get; }
			[NotNull]
			public HashSet<Defendant> RequestedDefendants { get; }
			[CanBeNull]
			public string SubjectPremises { get; }
			[CanBeNull]
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }
			public SelectedData SelectedData { get; }

			public Request([NotNull] IEnumerable<TractPropertyAccount> source, bool createTaxStatement, int? taxYearToBeExcluded, [NotNull] TaxRecordSource taxRecordSource, [NotNull] HashSet<Defendant> requestedDefendants, [CanBeNull] string subjectPremises, [CanBeNull] DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
			{
				Source = source;
				CreateTaxStatement = createTaxStatement;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				TaxRecordSource = taxRecordSource;
				RequestedDefendants = requestedDefendants;
				SubjectPremises = subjectPremises;
				DocumentType = documentType;
				SelectedTracts = selectedTracts;
				SelectedData = selectedData;
			}
		}

		private PropertyTaxStatementModelForTemplates ConvertToPropertyTaxStatementModelForTemplates(TractPropertyAccount source, bool createTaxStatement, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, ICollection<Defendant> requestedDefendants, string subjectPremises, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData templateData)
		{
			var orderedDefendants = source.Tract.ActiveDefendants
										  .Intersect(requestedDefendants)
										  .Where(x => x.Capacity != Capacity.Purchaser) // this should include all defendants except for purchasers
										  .ToList();
			var defendantNames = orderedDefendants
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.GetDescriptionWithCapacity().ToString())
				.ToList();
			var taxRecords = taxRecordSource.GetTaxRecords(source).ToList();
			var propertyAccount = new PropertyTaxStatementModelForTemplates
			{
				AccountNumber = source.AccountNumber,
				LegalDescription = source.Tract.LegalDescription,
				SubjectPremises = subjectPremises ?? "",
				AccountType = source.AccountType.Key,
				AssessedName = source.Tract.AssessedName,
				Defendants = _mediator.Send(new ConvertToDefendantModelForTemplatesList.Request(orderedDefendants, source.Tract.Case, templateData, taxYearToBeExcluded, taxRecordSource, documentType, selectedTracts)).Result,
				MarketValue = source.Tract.MarketValue,
				CreateTaxSchedule = createTaxStatement,
				JurisdictionCode = source.Jurisdiction.JurisdictionCode,
				HasMarketValue = source.Tract.MarketValue > 0,
				IsTaxWarrantType = source.Tract.Case.SuitType == SuitType.TaxWarrant,
				DefendantNames = defendantNames,
				Ownership = defendantNames.CombineAsEnglishSentence(),
				SubTotal = _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplates.Request(taxRecords)).Result,
				TaxYearSubTotals = _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplatesList.Request(taxRecords)).Result,
				SubjurisdictionSubTotals = _mediator.Send(new ConvertToSubjurisdictionSubtotalList.Request(taxRecords)).Result,
				TaxYearsDue = taxRecords.Select(x => x.TaxYear).ToList()
			};

			_mediator.Send(new ConvertToParties.Request(new List<TractPropertyAccount>
															{
																source
															})).Result.ForEach(x => propertyAccount.Plaintiffs.Add(x.Name));
			return propertyAccount;
		}

		private List<PropertyTaxStatementModelForTemplates> Convert(IEnumerable<TractPropertyAccount> source, bool createTaxStatement, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, HashSet<Defendant> requestedDefendants, string subjectPremises, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
		{
			var propertyTaxStatements = source
				.Select(tractPropertyAccount => ConvertToPropertyTaxStatementModelForTemplates(tractPropertyAccount, createTaxStatement, taxYearToBeExcluded, taxRecordSource, requestedDefendants, subjectPremises, documentType, selectedTracts, selectedData))
				.ToList();
			if (propertyTaxStatements.Any())
			{
				propertyTaxStatements.Last().AddPageBreak = false;
			}
			return propertyTaxStatements;
		}

		protected override IList<PropertyTaxStatementModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.CreateTaxStatement, request.TaxYearToBeExcluded, request.TaxRecordSource, request.RequestedDefendants, request.SubjectPremises, request.DocumentType, request.SelectedTracts, request.SelectedData);
		}
	}
}