using System;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToLetterDefendantModelForTemplates : RequestHandler<ConvertToLetterDefendantModelForTemplates.Request, LetterDefendantModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToLetterDefendantModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<LetterDefendantModelForTemplates>
		{
			public int? TaxYearToBeExcluded { get; }
			public int NumberOfInLineTracts { get; }
			public DocumentType DocumentType { get; }
			public Defendant Source { get; }
			public SettingLocationType SettingLocationType { get; }
			public StateCourt TrialCourt { get; }
			public CourtType TrialCourtType { get; }
			public string OtherLocation { get; }

			public Request(Defendant source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation)
			{
				Source = source;
				SettingLocationType = settingLocationType;
				TrialCourt = trialCourt;
				TrialCourtType = trialCourtType;
				OtherLocation = otherLocation;
			}

			public Request(Defendant source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType) 
				: this(source, settingLocationType, trialCourt, trialCourtType, otherLocation)
			{
				HaveNumberOfInLineTracts = true;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				NumberOfInLineTracts = numberOfInLineTracts;
				DocumentType = documentType;
			}

			public bool HaveNumberOfInLineTracts { get; }
		}

		private LetterDefendantModelForTemplates Initialize(Defendant source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation)
		{
			var jurisdiction = source.GetLinkedTracts().SelectMany(y => TractPropertyAccountFilter.Active.GetFrom(y)).Select(y => y.Jurisdiction).FirstOrDefault()
			                   ?? source.Case.Plaintiffs.FirstOrDefault(y => !(y.ClientSubjurisdiction is null)).ToNonNull().ClientSubjurisdiction.ToNonNull().Jurisdiction.ToNonNull();

			var @case = source.Case.ToNonNull();
			var defendantMailingAddress = _mediator.Send(new GetDefendantMailingAddressWithFallbackToServiceAddress.Request(source)).Result;
			var letterDefendant = new LetterDefendantModelForTemplates
			{
				Name = source.Name,
				Address = _mediator.ToContactDetails(defendantMailingAddress),
				MvbaContact = _mediator.Send(new ConvertToMvbaContactModelForTemplates.Request(jurisdiction)).Result,
				LetterHeadOfficeAddress = !(jurisdiction.LetterheadOffice?.MailingAddress is null)
					? jurisdiction.LetterheadOffice.MailingAddress.ToLetterAddress()
					: "",
				CaseDetails = _mediator.Send(new ConvertToCaseDetailsModelForTemplates.Request(@case, settingLocationType, trialCourt is null ? "" : trialCourt.CourtNumber, trialCourtType, otherLocation)).Result
			};
			if (!(source.Case is null))
			{
				letterDefendant.TitleStyling = _mediator.Send(new ConvertToTitleStylingTemplateData.Request(@case)).Result;
			}
			return letterDefendant;
		}

		public LetterDefendantModelForTemplates Convert(Defendant source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType)
		{
			var tractsForThisDefendant = source.GetLinkedTracts().ToList();
			var lienHolders = tractsForThisDefendant.SelectMany(x => x.Defendants)
				.Where(x => (x.Capacity == Capacity.Lienholder || x.Capacity == Capacity.JudgmentLienholder) && x.DefendantType != SuitDefendantType.FederalGovernment)
				.Distinct()
				.Select(x => x.Name).ToList();
			var tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(tractsForThisDefendant.OrderBy(x => x.DisplayOrderNumber).ToList(), documentType.TaxRecordSource, taxYearToBeExcluded, documentType)).Result;
			var @case = source.Case;
			var filingCounty = @case.FilingCounty;
			var districtClerk = filingCounty?.Clerks.FirstOrDefault(x => x.ClerkType == ClerkType.DistrictClerk);

			var letterDefendant = Initialize(source, settingLocationType, trialCourt, trialCourtType, otherLocation);
			letterDefendant.Description = source.GetDescription().ToString();
			letterDefendant.Jurisdictions = _mediator.Send(new ConvertToJurisdictionTaxSummaryModelForTemplatesList.Request(tractsForThisDefendant, taxYearToBeExcluded, documentType.TaxRecordSource, documentType)).Result;
			letterDefendant.CoPlaintiffs = _mediator.Send(new ConvertToCoPlaintiffTaxSummaryForTemplates.Request(tractsForThisDefendant, documentType)).Result.ToList();
			letterDefendant.TitleResearchFeeSummary = _mediator.Send(new ConvertToTitleResearchFeeSummaryModelForTemplates.Request(source.Case)).Result;
			letterDefendant.Tracts = tracts;
			letterDefendant.DistrictClerkPhoneNumber = districtClerk?.Phone?.ToString() ?? "";
			letterDefendant.DistrictClerkMailingAddress = _mediator.ToContactDetails(districtClerk?.Address).ToNonNull().FormatUsingSeparator(", ");
			letterDefendant.CourtCosts = @case.CaseFees.FirstOrDefault(x => x.Type == SuitCaseFeeType.CourtCosts)?.Amount ?? 0m;
			letterDefendant.HasLienHolders = lienHolders.Any();
			letterDefendant.LienHolders = lienHolders.CombineAsEnglishSentence();
			letterDefendant.NeedSeparatePage = tracts.Count > numberOfInLineTracts;
			letterDefendant.PrintPersonalLiabilityLetter = source.HasPersonalLiability();
			letterDefendant.PrintNoPersonalLiabilityLetter = source.HasNoPersonalLiability();
			letterDefendant.PrintLienHolderLetter = source.IsLienHolder();
			letterDefendant.PrintGovernmentLienHolderLetter = source.IsGovernmentLienHolder();
			letterDefendant.ControlNumber = @case.ControlNumber;
			if (!(source.Case is null))
			{
				letterDefendant.Plaintiffs = @case.Plaintiffs.Select(x => x.Name).ToList();
			}
			return letterDefendant;
		}

		protected override LetterDefendantModelForTemplates Handle(Request request)
		{
			if (request.HaveNumberOfInLineTracts)
			{
				return Convert(request.Source, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation, request.TaxYearToBeExcluded, request.NumberOfInLineTracts, request.DocumentType);
			}
			return Initialize(request.Source, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation);
		}
	}
}