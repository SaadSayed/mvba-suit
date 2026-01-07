using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Defendant = SuitSystem.Core.Domain.Defendant;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxOfficeModelForTemplatesList : RequestHandler<ConvertToTaxOfficeModelForTemplatesList.Request, IList<TaxOfficeModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTaxOfficeModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<TaxOfficeModelForTemplates>>
		{
			public IList<Tract> Tracts { get; }
			public bool CreateTaxStatement { get; }
			public int? TaxYearToBeExcluded { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public HashSet<Defendant> RequestedDefendants { get; }
			public string SubjectPremises { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }
			public SelectedData SelectedData { get; }

			public Request([NotNull] IList<Tract> tracts, bool createTaxStatement, int? taxYearToBeExcluded, [NotNull] TaxRecordSource taxRecordSource, [NotNull] HashSet<Defendant> requestedDefendants, [CanBeNull] string subjectPremises, [CanBeNull] DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
			{
				Tracts = tracts;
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

		private List<TaxOfficeModelForTemplates> Convert(IList<Tract> tracts, bool createTaxStatement, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, HashSet<Defendant> requestedDefendants, string subjectPremises, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
		{
			var tractPropertyAccounts = tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).ToList();
			var taxOffices = tractPropertyAccounts
				.GroupBy(x=> new{x.Jurisdiction.TaxCollectorName, x.Jurisdiction.County.Name})
				.Select(x=>x.First())
				.Select(tractPropertyAccount => _mediator.Send(new ConvertToTaxOfficeModelForTemplates.Request(tractPropertyAccounts, tractPropertyAccount, createTaxStatement, taxYearToBeExcluded, taxRecordSource, requestedDefendants, subjectPremises, documentType, selectedTracts, selectedData)).Result)
				.ToList();
			// Set the Title Research Fees
			if (tracts.Any())
			{
				_mediator.Send(new DetermineCTATitleResearchFees.Request(taxOffices, tracts.First().Case)).Wait();
			}
			if (taxOffices.Any())
			{
				taxOffices.Last().AddPageBreak = false;
			}
			return taxOffices;
		}

		protected override IList<TaxOfficeModelForTemplates> Handle(Request request)
		{
			return Convert(request.Tracts, request.CreateTaxStatement, request.TaxYearToBeExcluded, request.TaxRecordSource, request.RequestedDefendants, request.SubjectPremises, request.DocumentType, request.SelectedTracts, request.SelectedData);
		}
	}

	[UsedImplicitly]
	public sealed class ConvertToTaxOfficeModelForTemplates : RequestHandler<ConvertToTaxOfficeModelForTemplates.Request, TaxOfficeModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTaxOfficeModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TaxOfficeModelForTemplates>
		{
			public TractPropertyAccount Source { get; }
			public bool CreateTaxStatement { get; }
			public int? TaxYearToBeExcluded { get; }
			public TaxRecordSource TaxRecordSource { get; }
			public HashSet<Defendant> RequestedDefendants { get; }
			public string SubjectPremises { get; }
			public DocumentType DocumentType { get; }
			public IReadOnlyList<Tract> SelectedTracts { get; }
			public SelectedData SelectedData { get; }
			public IEnumerable<TractPropertyAccount> TractPropertyAccounts { get; }

			public Request([NotNull] IEnumerable<TractPropertyAccount> tractPropertyAccounts, [NotNull] TractPropertyAccount source, bool createTaxStatement, int? taxYearToBeExcluded, [NotNull] TaxRecordSource taxRecordSource, [NotNull] HashSet<Defendant> requestedDefendants, [CanBeNull] string subjectPremises, DocumentType documentType, [NotNull] IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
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
				TractPropertyAccounts = tractPropertyAccounts;
			}
		}

		private TaxOfficeModelForTemplates Convert(IEnumerable<TractPropertyAccount> tractPropertyAccounts, TractPropertyAccount source, bool createTaxStatement, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource, HashSet<Defendant> requestedDefendants, string subjectPremises, DocumentType documentType, IReadOnlyList<Tract> selectedTracts, SelectedData selectedData)
		{
			var jurisdiction = source.Jurisdiction;
			var taxOffice = new TaxOfficeModelForTemplates
				                {
					                TaxCollectorName = jurisdiction.TaxCollectorName,
					                CountyName = jurisdiction.County.Name,
					                TaxCollectorTitle = jurisdiction.TaxCollectorTitle,
					                TaxOfficeAddress = jurisdiction.MailingAddress.FormatUsingCommaSeparator(),
					                TaxCollectorIsMale = !(jurisdiction.TaxCollectorCourtesyTitle is null) && jurisdiction.TaxCollectorCourtesyTitle.Description == CourtesyTitleType.Mr.Description
				                };
			var tractPropertyAccountsList = tractPropertyAccounts.ToList();
			var taxOfficeTractPropertyAccounts = tractPropertyAccountsList
				.Where(x => x.Jurisdiction.TaxCollectorName == jurisdiction.TaxCollectorName)
				.Where(x => x.Jurisdiction.County == jurisdiction.County)
				.ToList();
			var taxOfficePropertyDefendants = tractPropertyAccountsList.SelectMany(x => x.Tract.ActiveDefendants).Distinct().ToList();

			taxOffice.PropertyTaxStatements = _mediator.Send(new ConvertToPropertyTaxStatementModelForTemplatesList.Request(taxOfficeTractPropertyAccounts, createTaxStatement, taxYearToBeExcluded, taxRecordSource, requestedDefendants, subjectPremises, documentType, selectedTracts, selectedData)).Result;
			var plaintiffs = _mediator.Send(new ConvertToParties.Request(taxOfficeTractPropertyAccounts)).Result.ToList();
			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(plaintiffs)).Result;
			foreach (var plaintiff in parties)
			{
				taxOffice.Plaintiffs.Add(plaintiff.Name);
				taxOffice.PlaintiffsWithCollectingFor.Add(plaintiff.CollectingFor);
				taxOffice.PlaintiffsCollectingForSubjurisdictionNames.AddRange(plaintiff.CollectingForNameList);
			}
			taxOffice.PlaintiffNamesList = taxOffice.Plaintiffs.CombineAsEnglishSentence();
            taxOffice.PartyTypeList = parties.Where(x => x.IsClient)
                .Where(x => x.IsPlaintiff || x.IsIntervenor)
                .Select(x => x.IsPlaintiff ? "Plaintiff" : "Intervenor")
                .ToList().CombineAsEnglishSentence();

			taxOffice.PropertyOwners = _mediator.Send(new ConvertPropertyOwnerToDefendantModelForTemplatesList.Request(
				         taxOfficePropertyDefendants,
				         source.Tract.Case,
						 selectedData,
				         taxYearToBeExcluded,
						 taxRecordSource,
						 documentType,
				         selectedTracts)).Result;
			taxOffice.PropertyOwnersDescriptionsWithCapacity = taxOfficePropertyDefendants
				.Where(x => x.Capacity == Capacity.NoPersonalLiability || x.Capacity == Capacity.PersonalLiability)
				.Select(x => x.GetDescriptionWithCapacity().ToString())
				.ToList();
			taxOffice.PropertyOwnersNames = taxOfficePropertyDefendants
				.Where(x => x.Capacity == Capacity.NoPersonalLiability || x.Capacity == Capacity.PersonalLiability)
				.Select(x => x.Name)
				.ToList();
			taxOffice.HasPropertyOwners = taxOffice.PropertyOwners.Any();
			taxOffice.PropertyLienholders = _mediator.Send(
				new ConvertLienholdersToDefendantModelForTemplatesList.Request(
						 taxOfficePropertyDefendants,
				         source.Tract.Case,
						 selectedData,
				         taxYearToBeExcluded,
						 taxRecordSource,
						 documentType,
				         selectedTracts)).Result;
			taxOffice.PropertyLienholdersDescriptionsWithCapacity = taxOfficePropertyDefendants.Where(x => x.Capacity == Capacity.Lienholder).Select(x => x.GetDescriptionWithCapacity().ToString()).ToList();
			taxOffice.PropertyLienholdersNames = taxOfficePropertyDefendants.Where(x => x.Capacity == Capacity.Lienholder).Select(x => x.Name).ToList();
			taxOffice.HasPropertyLienholders = taxOffice.PropertyLienholders.Any();
			taxOffice.Purchasers = _mediator.Send(new ConvertPurchasersToDefendantModelForTemplatesList.Request(
					     taxOfficePropertyDefendants,
				         source.Tract.Case,
						 selectedData,
				         taxYearToBeExcluded,
						 taxRecordSource,
						 documentType,
				         selectedTracts)).Result;
			taxOffice.PurchasersDescriptionsWithCapacity = taxOfficePropertyDefendants.Where(x => x.Capacity == Capacity.Purchaser).Select(x => x.GetDescriptionWithCapacity().ToString()).ToList();
			taxOffice.PurchasersNames = taxOfficePropertyDefendants.Where(x => x.Capacity == Capacity.Purchaser).Select(x => x.Name).ToList();
			taxOffice.HasPurchasers = taxOffice.Purchasers.Any();

			var subTotals = taxOffice.PropertyTaxStatements.Select(x => x.SubTotal).ToList();
			var currentDueDate = subTotals.FirstOrDefault()?.DueDate;
			var nextDueDate = currentDueDate.GetValueOrDefault().AddMonths(1);
			var thirdDueDate = nextDueDate.AddMonths(1);
			var fourthDueDate = thirdDueDate.AddMonths(1);

			taxOffice.TotalTaxDue = subTotals.Sum(y => y.TotalAmountDue).RoundUpToNearestPenny();
			taxOffice.TaxCalcMonthYear = currentDueDate.GetValueOrDefault().DisplayAs_September_1976();

			taxOffice.TotalTaxDueNextMonth = subTotals.Sum(y => y.TotalAmountDueNextMonth).RoundUpToNearestPenny();
			taxOffice.TaxCalcNextMonthYear = nextDueDate.DisplayAs_September_1976();

			taxOffice.TotalTaxDueThirdMonth = subTotals.Sum(y => y.TotalAmountDueThirdMonth).RoundUpToNearestPenny();
			taxOffice.TaxCalcThirdMonthYear = thirdDueDate.DisplayAs_September_1976();

			taxOffice.TotalTaxDueFourthMonth = subTotals.Sum(y => y.TotalAmountDueFourthMonth).RoundUpToNearestPenny();
			taxOffice.TaxCalcFourthMonthYear = fourthDueDate.DisplayAs_September_1976();

			var taxRecords = taxOffice.PropertyTaxStatements.SelectMany(x => x.TaxYearsDue);
			taxOffice.TaxYearsDue = taxRecords.Select(z => z).Distinct().ToList();

			taxOffice.PropertyAccountNumbers = tractPropertyAccountsList.Select(x => x.AccountNumber).ToList();
			foreach (var taxStatement in taxOffice.PropertyTaxStatements)
			{
				var description = taxStatement.LegalDescription ?? "";
				var accountNumber = taxStatement.AccountNumber;
				var descriptionWithAccountNumber = description.TrimEnd() + " (Account No. " + accountNumber + ")";
				taxOffice.PropertyAccountDescriptions.Add(descriptionWithAccountNumber);
			}
			taxOffice.PropertyAccountNumbers = taxOffice.PropertyTaxStatements.Select(x => x.AccountNumber).ToList();
			taxOffice.PropertyAccountNumbersList = taxOffice.PropertyTaxStatements.Select(x => x.AccountNumber).ToList().CombineAsEnglishSentence();

			return taxOffice;
		}

		protected override TaxOfficeModelForTemplates Handle(Request request)
		{
			return Convert(request.TractPropertyAccounts, request.Source, request.CreateTaxStatement, request.TaxYearToBeExcluded, request.TaxRecordSource, request.RequestedDefendants, request.SubjectPremises, request.DocumentType, request.SelectedTracts, request.SelectedData);
		}
	}
}