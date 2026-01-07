using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using FluentNHibernate.Utils;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc.TemplateData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class WriteMassMailReportOptionsFile : RequestHandler<WriteMassMailReportOptionsFile.Request, Tuple<string, Notification>>
	{
		public const string MassMailReportPath = "MassMailReportPath";

		private readonly IMediator _mediator;
		private readonly IDocumentGenerationMessageHandler _documentGenerationMessageHandler;

		[System.Diagnostics.DebuggerStepThrough]
		public WriteMassMailReportOptionsFile(
			IMediator mediator,
			IDocumentGenerationMessageHandler documentGenerationMessageHandler)
		{
			_mediator = mediator;
			_documentGenerationMessageHandler = documentGenerationMessageHandler;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<Tuple<string, Notification>>
		{
			public Request(SubstantialListQueryModel substantialListQueryModel, DateTime fileNameDateTime, Jurisdiction jurisdiction, string directory, RavenWorkOrder workOrder, Dictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, string reportComments, string runType, bool aggregateTaxDueByOwner, AccountsOrTaxRecords halfPayType, AccountsOrTaxRecords quarterPayType, string batchLabel, string alteringUserLoginName, DataLoadEvent dataLoadEvent)
			{
				SubstantialListQueryModel = substantialListQueryModel;
				FileNameDateTime = fileNameDateTime;
				Jurisdiction = jurisdiction;
				Directory = directory;
				WorkOrder = workOrder;
				SubjurisdictionKeyToLetterDetails = subjurisdictionKeyToLetterDetails;
				ReportComments = reportComments;
				RunType = runType;
				AggregateTaxDueByOwner = aggregateTaxDueByOwner;
				HalfPayType = halfPayType;
				QuarterPayType = quarterPayType;
				BatchLabel = batchLabel;
				AlteringUserLoginName = alteringUserLoginName;
				DataLoadEvent = dataLoadEvent;
			}

			public SubstantialListQueryModel SubstantialListQueryModel { get; }
			public DateTime FileNameDateTime { get; }
			public Jurisdiction Jurisdiction { get; }
			public string Directory { get; }
			public RavenWorkOrder WorkOrder { get; }
			public Dictionary<string, MassMailLetterSummary> SubjurisdictionKeyToLetterDetails { get; }
			public string ReportComments { get; }
			public string RunType { get; }
			public bool AggregateTaxDueByOwner { get; }
			public AccountsOrTaxRecords HalfPayType { get; }
			public AccountsOrTaxRecords QuarterPayType { get; }
			public string BatchLabel { get; }
			public string AlteringUserLoginName { get; }
			public DataLoadEvent DataLoadEvent { get; }
		}

		protected override Tuple<string, Notification> Handle(Request request)
		{
			var fileName = "MassMail_" + request.Jurisdiction.JurisdictionCode + "_" + request.FileNameDateTime.DisplayAs_19760923_UNDERSCORE_211532() + "__ReportOptions.docx";
			var filePath = Path.Combine(request.Directory, fileName);

			WriteMassMailReportOptions(request.SubstantialListQueryModel, request.FileNameDateTime, request.Jurisdiction, filePath, request.WorkOrder, request.SubjurisdictionKeyToLetterDetails, request.ReportComments, request.RunType, request.AggregateTaxDueByOwner, request.HalfPayType, request.QuarterPayType, request.BatchLabel, request.AlteringUserLoginName, request.DataLoadEvent);
			var tempFilePath = filePath;
			return new Tuple<string, Notification>(tempFilePath, Notification.Empty);
		}

		private void WriteMassMailReportOptions(SubstantialListQueryModel substantialListQueryModel, DateTime filenameDateTime, Jurisdiction jurisdiction, string filePath, RavenWorkOrder workOrder, Dictionary<string, MassMailLetterSummary> subjurisdictionKeyToLetterDetails, string reportComments, string runType, bool aggregateTaxDueByOwner, AccountsOrTaxRecords halfPayType, AccountsOrTaxRecords quarterPayType, string batchLabel, string alteringUserLoginName, DataLoadEvent dataloadEvent)
		{
			var alteringUser = _mediator.TryGetUserAndResolveAlias(alteringUserLoginName);
			var templateData = new MassMailOptionsReportTemplateData
			{
				OperatorName = alteringUser?.DisplayName ?? "Unknown",
				OutputPath =  filePath,
				TemplateClassName = "MassMailOptionsReport",
				TemplateDllPath = "MassMailOptionsReport.dll"
			};

			PopulateTemplateData(templateData, substantialListQueryModel, filenameDateTime, jurisdiction, workOrder, subjurisdictionKeyToLetterDetails, alteringUser?.DisplayName ?? "Unknown", reportComments, runType, aggregateTaxDueByOwner, halfPayType, quarterPayType, batchLabel, dataloadEvent);

			_documentGenerationMessageHandler.GenerateDocument(templateData);
		}

		private void PopulateTemplateData(MassMailOptionsReportTemplateData templateData, SubstantialListQueryModel queryModel, DateTime filenameDateTime, Jurisdiction jurisdiction, RavenWorkOrder workOrder, Dictionary<string, MassMailLetterSummary> subjurisdictionIdToLetterDetails, string operatorName, string reportComments, string runType, bool aggregateTaxDueByOwner, AccountsOrTaxRecords halfPayType, AccountsOrTaxRecords quarterPayType, string batchLabel, DataLoadEvent dataloadEvent)
		{
            // alphabetical -------------------------------------
            templateData.AggregateTaxDueByOwner = aggregateTaxDueByOwner;
            templateData.AmountType = queryModel.AmountType?.Description ?? "";
            templateData.Bankruptcies = queryModel.Bankruptcies;
            templateData.BatchLabel = batchLabel;
            templateData.CalculationMonth = queryModel.TaxCalculationMonth?.ToString() ?? "";
            templateData.CalculationYear = queryModel.TaxCalculationYear?.ToString() ?? "";
            templateData.CanceledTaxRecords = queryModel.CanceledTaxRecords;
            templateData.Client = jurisdiction.JurisdictionCode + ": " + jurisdiction.ContractSortName;
            templateData.CurrentDateTime = filenameDateTime;
            templateData.CutOffDate = workOrder.CutOffDate is null ? "" : workOrder.CutOffDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            templateData.DataLoadEvent = dataloadEvent;
            templateData.DeadlineDate = workOrder.DeadlineDate is null ? "" : workOrder.DeadlineDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            templateData.HalfPayType = halfPayType.Description;
            templateData.HalfPays = queryModel.HalfPays;

            if (queryModel.ExcludedHoldKeys.Any())
            {
                var holds = _mediator.GetUserSelectableHoldsInDisplayOrder().ToList();
                templateData.Holds = string.Join(", ", holds.Where(x => !queryModel.ExcludedHoldKeys.Contains(x.Key)).Select(x => x.Name));
            }
            templateData.IncludeCorrectionNotice = workOrder.IncludeCorrectionNotice ? "Y" : "N";
            templateData.InsolventTaxRecords = queryModel.InsolventTaxRecords;
            templateData.InvalidNames = queryModel.InvalidNames;
            templateData.Judgments = queryModel.Judgments;
            templateData.LetterDate = !workOrder.LetterDate.HasValue ? "" : workOrder.LetterDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            templateData.NonDelinquent = queryModel.NonDelinquent;
            templateData.NumberOfMonths = workOrder.NumberOfMonths.ToString();
            templateData.OperatorName = operatorName;
            templateData.PaidTaxRecords = queryModel.PaidTaxRecords;
            templateData.PropertyAccounts = new List<MassMailPropertyAccount>();
            if (queryModel.PropertyTypes.Any())
            {
                var propertyTypes = queryModel.PropertyTypes.Count == PropertyAccountType.GetAll().Count()
                    ? "All"
                    : string.Join(", ", queryModel.PropertyTypes.Select(x => PropertyAccountType.GetFor(x).OrDefault().Description));
                templateData.PropertyTypes = propertyTypes;
            }
            templateData.QuarterPayType = quarterPayType.Description;
            templateData.QuarterPays = queryModel.QuarterPays;
            templateData.ReportComments = reportComments;
            templateData.Returns = IncludeExcludeOnly.GetFor(queryModel.Returns).Description;
            templateData.RunType = runType;

            templateData.SelectedSubjurisdictions = jurisdiction.Subjurisdictions
                .Where(x => x.Active && (workOrder.SelectedSubjurisdictionKeys is null || workOrder.SelectedSubjurisdictionKeys.Count == 0) || workOrder.SelectedSubjurisdictionKeys?.Contains(x.Key) == true)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => _mediator.ToSubjurisdictionModel(x))
                .ToList();

            templateData.SpecificYearOption = GetSpecificYearOptionText(queryModel);
            var additional = GetAdditionalYearOptionText(queryModel);
            if (additional.Length > 0)
            {
                if (!templateData.SpecificYearOption.EndsWith(Environment.NewLine))
                {
                    templateData.SpecificYearOption += Environment.NewLine;
                }

                templateData.SpecificYearOption += additional;
            }
            templateData.SubjurisdictionIdToLetterDetails = subjurisdictionIdToLetterDetails.Values.OrderBy(x => x.Subjurisdiction.DisplayOrderNumber).ToList();
            templateData.Suits = queryModel.Suits;
            templateData.TaxCodeDate = !workOrder.TaxCodeDate.HasValue ? "" : workOrder.TaxCodeDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            templateData.TaxCodeYear = workOrder.TaxCodeYear?.ToString() ?? "";
            templateData.TaxRange = "";
            if (!(queryModel.AmountType is null) || queryModel.AmountDueRangeFrom >= 0 || templateData.AggregateTaxDueByOwner)
            {
                templateData.TaxRange = GetTaxRangeText(queryModel.AmountDueRangeFrom, queryModel.AmountDueRangeTo, templateData.AggregateTaxDueByOwner);
            }
            templateData.TemplateName = GetTemplateName(workOrder.LetterTemplate);
            templateData.WorkOrderComments = workOrder.Comments;
            templateData.WorkOrderNumber = workOrder.Number;

		}

        public static string GetTaxRangeText(decimal? amountDueRangeFrom, decimal? amountDueRangeTo, bool aggregateTaxDueByOwner)
        {
            var line = "";
            if (amountDueRangeFrom >= 0)
            {
                line += "greater than or equal to $" + amountDueRangeFrom.FormatAsDecimalValue(2);
            }
            if (amountDueRangeTo >= 0)
            {
                if (amountDueRangeFrom >= 0)
                {
                    line += " and ";
                }
                line += "less than or equal to $" + amountDueRangeTo.FormatAsDecimalValue(2);
            }

            if (aggregateTaxDueByOwner)
            {
                if (amountDueRangeFrom >= 0 || amountDueRangeTo >= 0)
                {
                    line += Environment.NewLine;
                }
                line += "(aggregated by property owner)";
            }

            return line;
        }

		public static string GetSpecificYearOptionText(SubstantialListQueryModel queryModel)
		{
			return GetSpecificYearOptionText(
				queryModel.MustOweIn, 
				queryModel.CannotOweIn, 
				queryModel.MustOweTaxesBefore,
				queryModel.CannotOweAnyTaxesBefore,
				queryModel.CurrentYear,
				queryModel.TaxRecordFilterType,
				queryModel.YearRangeFrom,
				queryModel.YearRangeTo);
		}

		private static string GetAdditionalYearOptionText(SubstantialListQueryModel queryModel)
		{
			var line = "";

			if (queryModel.CannotOweAnyTaxesBefore.HasValue)
			{
				line += "Can't owe taxes before: " + queryModel.CannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.CannotOweAnyTaxesAfter.HasValue)
			{
				line += "Can't owe taxes after: " + queryModel.CannotOweAnyTaxesAfter + Environment.NewLine;
			}

			if (queryModel.MostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Most recent taxes must be after: " + queryModel.MostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.RealPropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Real property type can't owe taxes before: " + queryModel.RealPropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Real property type most recent taxes must be after: " + queryModel.RealPropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Personal property type can't owe taxes before: " + queryModel.PersonalPropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Personal property type most recent taxes must be after: " + queryModel.PersonalPropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.OilPropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Oil property type can't owe taxes before: " + queryModel.OilPropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Oil property type most recent taxes must be after: " + queryModel.OilPropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Mobile Home property type can't owe taxes before: " + queryModel.MobileHomePropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Mobile Home property type most recent taxes must be after: " + queryModel.MobileHomePropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Other property type can't owe taxes before: " + queryModel.OtherPropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Other property type most recent taxes must be after: " + queryModel.OtherPropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			if (queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore.HasValue)
			{
				line += "Unknown property type can't owe taxes before: " + queryModel.UnknownPropertyTypeCannotOweAnyTaxesBefore + Environment.NewLine;
			}

			if (queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter.HasValue)
			{
				line += "Unknown property type most recent taxes must be after: " + queryModel.UnknownPropertyTypeMostRecentTaxesMustBeAfter + Environment.NewLine;
			}

			return line;
		}

		private static string GetSpecificYearOptionText(int? mustOweIn, int? cannotOweIn, int? mustOweTaxesBefore, int? cannotOweAnyTaxesBefore, int currentYear, TaxYearFilterType taxYearFilterType, int? yearRangeFrom, int? yearRangeTo)
		{
			if (mustOweIn is null && cannotOweIn is null && mustOweTaxesBefore is null && cannotOweAnyTaxesBefore is null && taxYearFilterType == TaxYearFilterType.All)
			{
				return "Include all tax records.";
			}

			var line = "";
			if (!(mustOweIn is null))
			{
				line += MustMustNotMay.Must.Description;
			}
			else if (!(cannotOweIn is null))
			{
				line += MustMustNotMay.MustNot.Description;
			}
			else
			{
				line += MustMustNotMay.May.Description;
			}
			line += " owe in " + currentYear;
			var connector = GetConnector(mustOweIn, cannotOweIn, mustOweTaxesBefore, cannotOweAnyTaxesBefore);
			line += " " + connector + " ";
			if (!(mustOweTaxesBefore is null))
			{
				line += MustMustNotMay.Must.Description.ToLowerInvariantString();
			}
			else if (!(cannotOweAnyTaxesBefore is null))
			{
				line += MustMustNotMay.MustNot.Description.ToLower();
			}
			else
			{
				line += MustMustNotMay.May.Description.ToLower();
			}
			line += " owe in prior years." + Environment.NewLine + "Include ";

			if (taxYearFilterType == TaxYearFilterType.ForCurrentYear)
			{
				line += "only tax records for " + currentYear;
			}
			else if (taxYearFilterType == TaxYearFilterType.PriorToCurrentYear)
			{
				line += "only tax records prior to " + currentYear;
			}
			else if (taxYearFilterType == TaxYearFilterType.PriorToAndIncludingCurrentYear)
			{
				line += "only tax records prior to and including " + currentYear;
			}
			else if (taxYearFilterType == TaxYearFilterType.BetweenYearsInclusive)
			{
				line += "only tax records";
				if (!(yearRangeFrom is null))
				{
					line += " from " + yearRangeFrom;
				}
				if (!(yearRangeTo is null))
				{
					line += " to " + yearRangeTo;
				}
			}
			else // all
			{
				line += "all tax records";
			}
			line += "." + Environment.NewLine;

			return line;
		}

		public static string GetConnector(int? mustOweIn, int? cannotOweIn, int? mustOweTaxesBefore, int? cannotOweAnyTaxesBefore)
		{
			var connector = "and";
			if (mustOweIn is null && cannotOweIn is null && (!(mustOweTaxesBefore is null) || !(cannotOweAnyTaxesBefore is null)) ||
			    !(cannotOweIn is null) && mustOweTaxesBefore is null && cannotOweAnyTaxesBefore is null)
			{
				connector = "but";
			}
			return connector;
		}

		public static string GetTemplateName(string templateControlNumber)
        {
            if (templateControlNumber is null)
            {
                return "Unknown";
            }

            var mediator = IoCUtility.GetInstance<IMediator>();
            var letterTemplate = mediator.TryGetLetterTemplate(templateControlNumber);
            return letterTemplate?.Name ?? templateControlNumber; // templateControlNumber could be one off "Letter for HMA"
		}
	}
}