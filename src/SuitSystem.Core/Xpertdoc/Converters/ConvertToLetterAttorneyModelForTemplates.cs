using System;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToLetterAttorneyModelForTemplates : RequestHandler<ConvertToLetterAttorneyModelForTemplates.Request, LetterAttorneyModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToLetterAttorneyModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<LetterAttorneyModelForTemplates>
		{
			public CaseAttorney Source { get; }
			public int? TaxYearToBeExcluded { get; }
			public int NumberOfInLineTracts { get; }
			public DocumentType DocumentType { get; }
			public SettingLocationType SettingLocationType { get; }
			public string TrialCourt { get; }
			public CourtType TrialCourtType { get; }
			public string OtherLocation { get; }

			public Request([NotNull] CaseAttorney source, int? taxYearToBeExcluded, int numberOfInLineTracts, [NotNull] DocumentType documentType, [CanBeNull] SettingLocationType settingLocationType, [CanBeNull] string trialCourt, [NotNull] CourtType trialCourtType, [CanBeNull] string otherLocation)
			{
				Source = source;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				NumberOfInLineTracts = numberOfInLineTracts;
				DocumentType = documentType;
				SettingLocationType = settingLocationType;
				TrialCourt = trialCourt;
				TrialCourtType = trialCourtType;
				OtherLocation = otherLocation;
			}
		}

		public LetterAttorneyModelForTemplates Convert(CaseAttorney source, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType, SettingLocationType settingLocationType, string trialCourt, CourtType trialCourtType, string otherLocation)
		{
			var activeTracts = source.Defendants.SelectMany(x => x.GetLinkedTracts()).GroupBy(x => x.Id).Select(x => x.First()).ToList();
			var jurisdiction = activeTracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Select(x => x.Jurisdiction).FirstOrDefault().ToNonNull();
			var tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(activeTracts, documentType.TaxRecordSource, taxYearToBeExcluded, documentType)).Result;
			var filingCounty = source.Case.FilingCounty;
			var districtClerk = filingCounty?.Clerks.FirstOrDefault(x => x.ClerkType == ClerkType.DistrictClerk);
			var letterAttorney = new LetterAttorneyModelForTemplates
				                     {
					                     Name = $"{source.Attorney.Name}, Attorney at Law{(string.IsNullOrEmpty(source.Attorney.FirmName) ? "" : Environment.NewLine + source.Attorney.FirmName)}",
					                     Address = _mediator.ToContactDetails(source.Attorney.Address),
					                     DefendantsRepresented = source.Defendants.Select(x => x.Name).ToList(),
					                     Jurisdictions = _mediator.Send(new ConvertToJurisdictionTaxSummaryModelForTemplatesList.Request(activeTracts, taxYearToBeExcluded, documentType.TaxRecordSource, documentType)).Result,
					                     CoPlaintiffs = _mediator.Send(new ConvertToCoPlaintiffTaxSummaryForTemplates.Request(activeTracts, documentType)).Result.ToList(),
					                     TitleResearchFeeSummary = _mediator.Send(new ConvertToTitleResearchFeeSummaryModelForTemplates.Request(source.Case)).Result,
					                     MvbaContact = _mediator.Send(new ConvertToMvbaContactModelForTemplates.Request(jurisdiction)).Result,
					                     Tracts = tracts,
					                     CaseDetails = _mediator.Send(new ConvertToCaseDetailsModelForTemplates.Request(source.Case, settingLocationType, trialCourt, trialCourtType, otherLocation)).Result,
					                     DistrictClerkPhoneNumber = districtClerk?.Phone?.ToString() ?? "",
					                     DistrictClerkMailingAddress = _mediator.ToContactDetails(districtClerk?.Address).ToNonNull().FormatUsingSeparator(", "),
					                     CourtCosts = source.Case.CaseFees.FirstOrDefault(x => x.Type == SuitCaseFeeType.CourtCosts)?.Amount??0,
					                     NeedSeparatePage = tracts.Count > numberOfInLineTracts,
					                     ControlNumber = source.Case.ControlNumber,
					                     LetterHeadOfficeAddress = jurisdiction.LetterheadOffice?.MailingAddress.ToLetterAddress() ?? ""
				                     };
			return letterAttorney;
		}

		protected override LetterAttorneyModelForTemplates Handle(Request request)
		{
			return Convert(request.Source, request.TaxYearToBeExcluded, request.NumberOfInLineTracts, request.DocumentType, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation);
		}
	}
}