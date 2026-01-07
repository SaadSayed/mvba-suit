using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxRecordSummaryTemplateData : RequestHandler<ConvertToTaxRecordSummaryTemplateData.Request, TaxRecordSummaryTemplateData>
	{
		private readonly IMediator _mediator;
		private readonly ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTaxRecordSummaryTemplateData(
			ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter, 
			IMediator mediator)
		{
			_mediator = mediator;
			_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter = tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<TaxRecordSummaryTemplateData>
		{
			public TemplateData.TemplateData TemplateData { get; }
			public Case Case { get; }
			public DocumentType DocumentType { get; }
			public HashSet<Tract> RequestedTracts { get; }
			public bool DisplayIntervenorTaxes { get; }

			public Request(TemplateData.TemplateData templateData, Case @case, DocumentType documentType, HashSet<Tract> requestedTracts, bool displayIntervenorTaxes)
			{
				TemplateData = templateData;
				Case = @case;
				DocumentType = documentType;
				RequestedTracts = requestedTracts;
				DisplayIntervenorTaxes = displayIntervenorTaxes;
			}
		}

		private TaxRecordSummaryTemplateData Convert(TemplateData.TemplateData templateData, Case @case, DocumentType documentType, HashSet<Tract> requestedTracts, bool displayIntervenorTaxes)
		{
			var caseFees = @case.CaseFees;
			if (documentType == DocumentType.WritOfExecution)
			{
				var adjustedCaseFees = caseFees.Where(caseFee => !(caseFee.Type == SuitCaseFeeType.CourtCosts && (caseFee.Payee?.Equals("District Clerk", StringComparison.CurrentCultureIgnoreCase)??false))).ToList();
				caseFees = adjustedCaseFees;
			}
			var caseFeeModels = _mediator.Send(new ConvertToCaseFeeModelForTemplatesList.Request(caseFees, nonPaidOnly:true)).Result.ToList();
			if (documentType == DocumentType.Judgment || documentType == DocumentType.OrderOfSale)
			{
				var adjustedCaseFees = caseFeeModels.Where(caseFee => caseFee.Description == SuitCaseFeeType.TitleResearchFee.DefaultDescription).ToList();
				caseFeeModels = adjustedCaseFees;
			}
			else if (documentType == DocumentType.PleaOfIntervention)
			{
				var adjustedCaseFees = caseFeeModels.Where(caseFee => caseFee.Description != SuitCaseFeeType.TitleResearchFee.DefaultDescription).ToList();
				caseFeeModels = adjustedCaseFees;
			}

			var subjurisdictionTotalSummaries = _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter.Convert(requestedTracts.ToList(), documentType.TaxRecordSource, templateData.TaxYearToBeExcluded, documentType);
			var intervenorTotalSummaries = _mediator.Send(new ConvertToIntervenorTaxRecordSummaryModelForTemplatesList.Request(requestedTracts)).Result;
			var coPlaintiffSummaryTotals = _mediator.Send(new ConvertToCoPlaintiffTaxRecordSummaryModelForTemplatesList.Request(requestedTracts, documentType, false)).Result;
			var allIntervenorsHaveTaxesDue = true;
			if (displayIntervenorTaxes)
			{
				allIntervenorsHaveTaxesDue = intervenorTotalSummaries.All(x => !x.AmountNotProvided);
			}
			var plaintiffTaxRecordSummaries = _mediator.Send(new ConvertToPlaintiffTaxRecordSummaryModelForTemplatesList.Request(requestedTracts.ToList(), documentType.TaxRecordSource, templateData.TaxYearToBeExcluded, documentType)).Result;

			var totalCaseFeesAmount = caseFeeModels.Sum(x => x.Amount);
			var totalDue = subjurisdictionTotalSummaries.Sum(x => x.TotalAmountDue) + totalCaseFeesAmount;
			var nextTotalDue = subjurisdictionTotalSummaries.Sum(x => x.TotalNextAmountDue) + totalCaseFeesAmount;
			var thirdMonthTotalDue = subjurisdictionTotalSummaries.Sum(x => x.TotalThirdMonthAmountDue) + totalCaseFeesAmount;
			var fourthMonthTotalDue = subjurisdictionTotalSummaries.Sum(x => x.TotalFourthMonthAmountDue) + totalCaseFeesAmount;

			if (displayIntervenorTaxes)
			{
				totalDue += intervenorTotalSummaries.Sum(x => x.TotalAmountDue);
				nextTotalDue += intervenorTotalSummaries.Sum(x => x.TotalNextAmountDue);
				thirdMonthTotalDue += intervenorTotalSummaries.Sum(x => x.TotalThirdMonthAmountDue);
				fourthMonthTotalDue += intervenorTotalSummaries.Sum(x => x.TotalFourthMonthAmountDue);
			}

			if (coPlaintiffSummaryTotals.Any())
			{
				totalDue += coPlaintiffSummaryTotals.Sum(x => x.TotalAmountDue);
				nextTotalDue += coPlaintiffSummaryTotals.Sum(x => x.TotalNextAmountDue);
				thirdMonthTotalDue += coPlaintiffSummaryTotals.Sum(x => x.TotalThirdMonthAmountDue);
				fourthMonthTotalDue += coPlaintiffSummaryTotals.Sum(x => x.TotalFourthMonthAmountDue);
			}

			var taxCalcDate = new DateTime(templateData.TaxCalculationYear, templateData.TaxCalculationMonth.MonthNumber, 1);
			var taxCalcMonthYearAsSentence = taxCalcDate.DisplayAs_September_1976();
			var taxCalcMonthYearNextAsSentence = taxCalcDate.AddMonths(1).DisplayAs_September_1976();
			var taxCalcMonthYearThirdMonthAsSentence = taxCalcDate.AddMonths(2).DisplayAs_September_1976();
			var taxCalcMonthYearFourthMonthAsSentence = taxCalcDate.AddMonths(3).DisplayAs_September_1976();
			var taxCalcMonthYear = templateData.TaxCalculationMonthYear;
			var nextTaxMonth = templateData.TaxCalculationMonth.MonthNumber + 1;
			var taxYear = templateData.TaxCalculationYear;
			if (nextTaxMonth > 12)
			{
				nextTaxMonth = 1;
				taxYear++;
			}
			var taxCalcMonthYearNext = $"{nextTaxMonth:00}/{taxYear}";
			var thirdTaxMonth = templateData.TaxCalculationMonth.MonthNumber + 2;
			if (thirdTaxMonth > 12)
			{
				thirdTaxMonth = 1;
				taxYear++;
			}
			var taxCalcMonthYearThirdMonth = $"{thirdTaxMonth:00}/{taxYear}";
			var fourthTaxMonth = templateData.TaxCalculationMonth.MonthNumber + 3;
			if (fourthTaxMonth > 12)
			{
				fourthTaxMonth = 1;
				taxYear++;
			}
			var taxCalcMonthYearFourthMonth = $"{fourthTaxMonth:00}/{taxYear}";

			if (documentType == DocumentType.OrderOfSale)
			{
				if (@case.HasJudgment)
				{
// ReSharper disable once PossibleInvalidOperationException
					taxCalcMonthYear = $"{@case.JudgmentDate.Value.Month:00}/{@case.JudgmentDate.GetYear()}";
					var nextJudgmentDate = @case.JudgmentDate.Value.AddMonths(1);
					taxCalcMonthYearNext = $"{nextJudgmentDate.GetMonth()}/{nextJudgmentDate.GetYear()}";
				}
			}
			var judgmentAmount = 0m;
			if (@case.HasJudgment)
			{
				judgmentAmount = @case.ActiveTracts
					.SelectMany(x => x.TractPropertyAccounts.Where(y => !y.Inactive))
					.SelectMany(x => x.JudgmentTaxRecords)
					.Sum(x => x.TotalDue);
			}
			var tracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(requestedTracts.ToList(), displayIntervenorTaxes, documentType.TaxRecordSource, templateData.TaxYearToBeExcluded, documentType)).Result;

            if (documentType == DocumentType.OrderOfSale)
            {
                // making this change specific to OrderOfSale as requested in BUGZ: 121728
                // user may have excluded specific tracts but the tract numbers need to be contiguous, so renumber them
                for (var i = 0; i < tracts.Count; i++)
                {
                    var tract = tracts[i];
                    tract.TractNumber = i + 1;
                }
            }

            var taxRecordSummaryTemplateData = new TaxRecordSummaryTemplateData
			                                   {
				                                   CaseFees = caseFeeModels,
				                                   SummaryTotals = subjurisdictionTotalSummaries,
				                                   IntervenorSummaryTotals = intervenorTotalSummaries,
				                                   CoPlaintiffSummaryTotals = coPlaintiffSummaryTotals,
				                                   DisplayCoPlaintiffAmounts = coPlaintiffSummaryTotals.Any(),
				                                   PlaintiffAmountsDue = _mediator.Send(new ConvertToPartyAmountModelForTemplatesList.Request(plaintiffTaxRecordSummaries)).Result,
				                                   TaxCalculationMonthYear = taxCalcMonthYear,
				                                   TaxCalculationMonthYearNext = taxCalcMonthYearNext,
				                                   TaxCalculationMonthYearThirdMonth = taxCalcMonthYearThirdMonth,
				                                   TaxCalculationMonthYearFourthMonth = taxCalcMonthYearFourthMonth,
				                                   TaxCalcMonthYearAsSentence = taxCalcMonthYearAsSentence,
				                                   TaxCalcMonthYearNextAsSentence = taxCalcMonthYearNextAsSentence,
				                                   TaxCalcMonthYearThirdMonthAsSentence = taxCalcMonthYearThirdMonthAsSentence,
				                                   TaxCalcMonthYearFourthMonthAsSentence = taxCalcMonthYearFourthMonthAsSentence,
				                                   TotalDue = allIntervenorsHaveTaxesDue ? totalDue?.RoundUpToNearestPenny() : null,
				                                   TotalDueNext = allIntervenorsHaveTaxesDue ? nextTotalDue?.RoundUpToNearestPenny() : null,
				                                   TotalDueThirdMonth = thirdMonthTotalDue.RoundUpToNearestPenny(),
				                                   TotalDueFourthMonth = fourthMonthTotalDue.RoundUpToNearestPenny(),
				                                   Tracts = tracts,
				                                   DisplayIntervenorTaxes = displayIntervenorTaxes,
				                                   IsJudgmentTaxes = documentType.TaxRecordSource == TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource,
				                                   AllIntervenorsHaveTaxesDue = allIntervenorsHaveTaxesDue,
				                                   JudgmentAmount = judgmentAmount.RoundUpToNearestPenny()
			                                   };
			return taxRecordSummaryTemplateData;
		}

		protected override TaxRecordSummaryTemplateData Handle(Request request)
		{
			return Convert(request.TemplateData, request.Case, request.DocumentType, request.RequestedTracts, request.DisplayIntervenorTaxes);
		}
	}
}