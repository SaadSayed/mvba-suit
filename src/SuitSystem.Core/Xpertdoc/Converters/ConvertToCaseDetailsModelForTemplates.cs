using System;


using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Core.Xpertdoc.Converters
{

	[UsedImplicitly]
	public sealed class ConvertToCaseDetailsModelForTemplates : RequestHandler<ConvertToCaseDetailsModelForTemplates.Request, CaseDetailsModelForTemplates>
	{

		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseDetailsModelForTemplates>
		{
			public Case Case { get; }
			public SettingLocationType SettingLocationType { get; }
			public string TrialCourt { get; }
			public CourtType TrialCourtType { get; }
			public string OtherLocation { get; }

			public Request([NotNull] Case @case)
			{
				Case = @case;
			}

			public Request([NotNull] Case @case, [CanBeNull] SettingLocationType settingLocationType, [CanBeNull] string trialCourt, [NotNull] CourtType trialCourtType, [CanBeNull] string otherLocation)
			{
				UseCourt = true;
				Case = @case;
				SettingLocationType = settingLocationType;
				TrialCourt = trialCourt;
				TrialCourtType = trialCourtType;
				OtherLocation = otherLocation;
			}

			public bool UseCourt { get; }
		}

		private static CaseDetailsModelForTemplates Convert(Case @case)
		{
			return Convert(@case, SettingLocationType.GetDefault(), null, CourtType.GetDefault(), null);
		}

		public static CaseDetailsModelForTemplates Convert(Case @case, SettingLocationType settingLocationType, string trialCourt, CourtType trialCourtType, string otherLocation)
		{
			var caseDetails = new CaseDetailsModelForTemplates
				                  {
					                  CauseNumber = @case.CauseNumber,
					                  PlaintiffStyling = @case.PlaintiffStyling,
					                  DefendantStyling = @case.DefendantStyling,
					                  Court = @case.FilingCourt.ToNonNull().GetCourtDescription(),
					                  FilingCounty = @case.FilingCounty?.Name
				                  };
			if (settingLocationType == SettingLocationType.IndividualCourt)
			{
				caseDetails.TrialCourt = !string.IsNullOrEmpty(trialCourt) ? GetTrialCourtDescription(trialCourt, trialCourtType) : @case.FilingCourt.ToNonNull().GetCourtDescription();
				caseDetails.OtherLocation = false;
			}
			else
			{
				caseDetails.TrialCourt = otherLocation;
				caseDetails.OtherLocation = true;
			}
			return caseDetails;
		}

		private static string GetTrialCourtDescription(string trialCourt, CourtType trialCourtType)
		{
			var courtNumber = string.IsNullOrEmpty(trialCourt) ? "______" : trialCourt;
			return trialCourtType.GetDescriptionForStyling(courtNumber);
		}

		protected override CaseDetailsModelForTemplates Handle(Request request)
		{
			if (request.UseCourt)
			{
				return Convert(request.Case, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation);
			}

			return Convert(request.Case);
		}
	}
}