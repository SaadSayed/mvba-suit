using System;
using System.Collections.Generic;
using System.Linq;

using FluentNHibernate.Utils;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToMassMailOptionsReportTemplateData : RequestHandler<ConvertToMassMailOptionsReportTemplateData.Request, MassMailOptionsReportTemplateData>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToMassMailOptionsReportTemplateData(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MassMailOptionsReportTemplateData Convert(string workOrderEventId, DateTime dateTime, string loginName)
        {
            _mediator.TryParseWorkOrderEventId(workOrderEventId, out var workOrder, out var workOrderEvent, out _); // checked
            var jurisdiction = _mediator.GetJurisdiction(workOrder.JurisdictionCode);
            var result = _mediator.Send(new GetWorkOrderEventPageModel.Request(workOrderEventId)).Result;
            if (result?.Item is null)
            {
                return new MassMailOptionsReportTemplateData();
            }
            var workOrderEventModel = result.Item;

            var templateData = new MassMailOptionsReportTemplateData();
            // alphabetical -------------------------------------
            if (!(workOrderEvent is null))
            {
                var options = workOrderEvent.MassMailReportOptions;

                templateData.AggregateTaxDueByOwner = options.AggregateTaxDueByOwner;
                templateData.AmountType = string.IsNullOrEmpty(options.AmountType) ? "" : AmountType.GetFor(options.AmountType).Description;
            }

            templateData.Bankruptcies = IncludeExcludeOnly.GetFor(workOrderEventModel.IncludeBankruptcyAccounts);
            templateData.BatchLabel = workOrderEventModel.BatchKey;
            templateData.CalculationMonth = workOrderEventModel.CalculationMonth;
            templateData.CalculationYear = workOrderEventModel.CalculationYear;

            if (!string.IsNullOrEmpty(workOrderEventModel.Canceled))
            {
                templateData.CanceledTaxRecords = IncludeExcludeOptions.GetFor(workOrderEventModel.Canceled).Option;
            }

            templateData.Client = jurisdiction.JurisdictionCode + ": " + jurisdiction.ContractSortName;
            templateData.CurrentDateTime = dateTime;
            templateData.CutOffDate = workOrder.CutOffDate is null ? "" : workOrder.CutOffDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            if (!(workOrderEvent is null))
            {
                var options = workOrderEvent.MassMailReportOptions;

                templateData.DataLoadEvent = options?.DataLoadEvent ?? new DataLoadEvent();
            }

            templateData.DeadlineDate = workOrder.DeadlineDate is null ? "" : workOrder.DeadlineDate.Value.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToShortDateString();
            templateData.HalfPayType = workOrderEventModel.HalfPayType.Key;

            if (!string.IsNullOrEmpty(workOrderEventModel.HalfPayInclude.Key))
            {
                templateData.HalfPays = IncludeExcludeOnly.GetFor(workOrderEventModel.HalfPayInclude.Key).EnumValue;
            }
            templateData.Holds = workOrderEventModel.Holds?.Select(x => _mediator.TryGetHold(x)).Where(x => !(x is null)).Where(x => !(x.Name is null)).Select(x => x.Name).ToList().CombineAsEnglishSentence() ?? "";
            templateData.IncludeCorrectionNotice = workOrder.IncludeCorrectionNotice ? "Y" : "N";

            if (!string.IsNullOrEmpty(workOrderEventModel.Insolvent))
            {
                templateData.InsolventTaxRecords = IncludeExcludeOnly.GetFor(workOrderEventModel.Insolvent).EnumValue;
            }
            templateData.InvalidNames = IncludeExcludeOptions.GetFor(workOrderEventModel.IncludeInvalidNames).Option;

            if (!string.IsNullOrEmpty(workOrderEventModel.Judgments.Key))
            {
                templateData.Judgments = IncludeExcludeOnly.GetFor(workOrderEventModel.Judgments.Key).EnumValue;
            }
            templateData.LetterDate = workOrderEventModel.LetterDate;

            if (workOrderEventModel.NonDelinquentTaxRecords)
            {
                templateData.NonDelinquent = IncludeExcludeOptions.GetFor(workOrderEventModel.NonDelinquentTaxRecords).Option;
            }
            templateData.NumberOfMonths = workOrderEventModel.NumberOfMonths;
            templateData.OperatorName = loginName;
            if (!string.IsNullOrEmpty(workOrderEventModel.Paid))
            {
                templateData.PaidTaxRecords = IncludeExcludeOptions.GetFor(workOrderEventModel.Paid).Option;
            }
            if (!(workOrderEventModel.PropertyAccounts is null))
            {
                templateData.PropertyAccounts = workOrderEventModel.PropertyAccounts
                    .Select(GetMassMailPropertyAccount)
                    .ToList();
            }
            templateData.PropertyTypes = workOrderEventModel.PropertyTypes is null ? "" : workOrderEventModel.PropertyTypes.Select(x => x.Description).ToList().CombineAsEnglishSentence();
            templateData.QuarterPayType = workOrderEventModel.QuarterPayType.Key;

            if (!string.IsNullOrEmpty(workOrderEventModel.QuarterPayInclude.Key))
            {
                templateData.QuarterPays = IncludeExcludeOnly.GetFor(workOrderEventModel.QuarterPayInclude.Key).EnumValue;
            }
            templateData.ReportComments = workOrder.ReportComments;

            if (!string.IsNullOrEmpty(workOrderEventModel.Returns.Key))
            {
                templateData.Returns = IncludeExcludeOnly.GetFor(workOrderEventModel.Returns.Key).Description;
            }
            templateData.RunType = workOrderEventModel.RunType;

            templateData.SelectedSubjurisdictions = jurisdiction.Subjurisdictions
                .Where(x => (x.Active && (workOrder.SelectedSubjurisdictionKeys is null || workOrder.SelectedSubjurisdictionKeys.Count == 0)) || workOrder.SelectedSubjurisdictionKeys?.Contains(x.Key) == true)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => _mediator.ToSubjurisdictionModel(x))
                .ToList();
            templateData.SpecificYearOption = GetSpecificYearOptionText(workOrderEventModel);

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            templateData.SubjurisdictionIdToLetterDetails = workOrderEventModel.EventTotals
                .Select(x => GetMassMailLetterSummary(x, subjurisdictionCache))
                .OrderBy(x => x.Subjurisdiction.DisplayOrderNumber)
                .ToList();
            templateData.TotalLetterCount = workOrderEventModel.LetterCount;
            templateData.TotalEnvelopeCount = workOrderEventModel.EnvelopeCount;

            if (!string.IsNullOrEmpty(workOrderEventModel.ActiveSuits.Key))
            {
                templateData.Suits = IncludeExcludeOnly.GetFor(workOrderEventModel.ActiveSuits.Key).EnumValue;
            }
            templateData.TaxCodeDate = string.IsNullOrEmpty(workOrderEventModel.TaxCodeDate) ? "" : workOrderEventModel.TaxCodeDate;
            templateData.TaxCodeYear = workOrderEventModel.TaxCodeYear;
            templateData.TaxRange = "";
            if (!(workOrderEvent is null))
            {
                var options = workOrderEvent.MassMailReportOptions;

                if (!(options.AmountType is null) || options.AmountDueRangeFrom >= 0 || options.AggregateTaxDueByOwner)
                {
                    templateData.TaxRange = WriteMassMailReportOptionsFile.GetTaxRangeText(options.AmountDueRangeFrom, options.AmountDueRangeTo, templateData.AggregateTaxDueByOwner);
                }
            }

            templateData.TemplateName = WriteMassMailReportOptionsFile.GetTemplateName(workOrderEventModel.LetterTemplate);
            templateData.WorkOrderComments = workOrder.Comments;
            templateData.WorkOrderNumber = workOrder.Number;

            return templateData;
        }

        private static MassMailLetterSummary GetMassMailLetterSummary(WorkOrderEventTotalModel source, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdiction = subjurisdictionCache.Get(source.SubjurisdictionKey);
            var massMailLetterSummary = new MassMailLetterSummary();
            massMailLetterSummary.LetterCount = int.Parse(source.LetterCount);
            massMailLetterSummary.EnvelopeCount = int.Parse(source.EnvelopeCount);
            massMailLetterSummary.PropertyCount = int.Parse(source.PropertyCount);
            massMailLetterSummary.EnterprisePropertyAccountIds = source.EnterprisePropertyAccountIds is null ? new HashSet<string>() : source.EnterprisePropertyAccountIds.ToHashSet();
            massMailLetterSummary.Subjurisdiction = new SuitSystem.Core.Service.SubjurisdictionModel
            {
                SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
                ContractSortName = subjurisdiction.ContractSortName,
                DisplayOrderNumber = subjurisdiction.DisplayOrderNumber
            };
            massMailLetterSummary.TotalBaseTax = decimal.Parse(source.TotalBaseTax);
            massMailLetterSummary.TotalTaxPenaltyAndInterest = decimal.Parse(source.TotalCalculatedTax);
            return massMailLetterSummary;
        }

        private static MassMailPropertyAccount GetMassMailPropertyAccount(MassMailPropertyAccountModel x)
        {
            return new MassMailPropertyAccount
            {
                AccountNumber = x.AccountNumber,
                GeoNumber = x.GeoNumber,
                AssessedName = x.AssessedName
            };
        }

        private static string GetSpecificYearOptionText(WorkOrderEventPageModel workOrderEventPageModel)
        {
            if (workOrderEventPageModel.TaxYearFilterType?.Description == TaxYearFilterType.All.DropDownDescription)
            {
                return "Include all tax records.";
            }

            var line = "";

            if (!string.IsNullOrEmpty(workOrderEventPageModel.CurrentYearRequirement?.Key))
            {
                if (workOrderEventPageModel.CurrentYearRequirement.Description == MustMustNotMay.Must.Description)
                {
                    line += MustMustNotMay.Must.Description;
                }
                else if (workOrderEventPageModel.CurrentYearRequirement.Description == MustMustNotMay.MustNot.Description)
                {
                    line += MustMustNotMay.MustNot.Description;
                }
                else
                {
                    line += MustMustNotMay.May.Description;
                }
            }

            if (!string.IsNullOrEmpty(line))
            {
                line = line + " ";
            }

            line += "owe in " + workOrderEventPageModel.CurrentYear;

            line += " " + GetConnector(workOrderEventPageModel) + " ";

            if (!string.IsNullOrEmpty(workOrderEventPageModel.CurrentYearRequirement?.Description))
            {
                if (workOrderEventPageModel.CurrentYearRequirement.Description == MustMustNotMay.Must.Description)
                {
                    line += MustMustNotMay.Must.Description.ToLowerInvariantString();
                }
                else if (workOrderEventPageModel.CurrentYearRequirement.Description == MustMustNotMay.MustNot.Description)
                {
                    line += MustMustNotMay.MustNot.Description.ToLower();
                }
                else
                {
                    line += MustMustNotMay.May.Description.ToLower();
                }
            }

            line += "owe in prior years." + Environment.NewLine + "Include ";

            if (workOrderEventPageModel.TaxYearFilterType?.Description == TaxYearFilterType.ForCurrentYear.Description)
            {
                line += "only tax records for " + workOrderEventPageModel.CurrentYear;
            }
            else if (workOrderEventPageModel.TaxYearFilterType?.Description == TaxYearFilterType.PriorToCurrentYear.Description)
            {
                line += "only tax records prior to " + workOrderEventPageModel.CurrentYear;
            }
            else if (workOrderEventPageModel.TaxYearFilterType?.Description == TaxYearFilterType.PriorToAndIncludingCurrentYear.Description)
            {
                line += "only tax records prior to and including " + workOrderEventPageModel.CurrentYear;
            }
            else if (workOrderEventPageModel.TaxYearFilterType?.Description == TaxYearFilterType.BetweenYearsInclusive.Description)
            {
                line += "only tax records";
                if (!(workOrderEventPageModel.TaxYearBegin is null))
                {
                    line += " from " + workOrderEventPageModel.TaxYearBegin;
                }

                if (!(workOrderEventPageModel.TaxYearEnd is null))
                {
                    line += " to " + workOrderEventPageModel.TaxYearEnd;
                }
            }
            else // all
            {
                line += "all tax records";
            }

            line += "." + Environment.NewLine;

            return line;
        }

        private static string GetConnector(WorkOrderEventPageModel model)
        {
            var connector = "and";

            if ((model.CurrentYearRequirement?.Description == MustMustNotMay.May.Description && model.PriorYearRequirement?.Description != MustMustNotMay.May.Description) ||
                (model.CurrentYearRequirement?.Description == MustMustNotMay.MustNot.Description && model.PriorYearRequirement?.Description == MustMustNotMay.May.Description))
            {
                connector = "but";
            }

            return connector;
        }

        protected override MassMailOptionsReportTemplateData Handle(Request request)
        {
            return Convert(request.WorkOrderEventId, request.DateTime, request.LoginName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MassMailOptionsReportTemplateData>
        {
            public Request(string workOrderEventId, DateTime dateTime, string loginName)
            {
                WorkOrderEventId = workOrderEventId;
                DateTime = dateTime;
                LoginName = loginName;
            }

            public string WorkOrderEventId { get; }
            public DateTime DateTime { get; }
            public string LoginName { get; }
        }
    }
}