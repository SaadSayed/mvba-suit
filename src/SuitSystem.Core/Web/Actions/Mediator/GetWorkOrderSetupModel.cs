using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetWorkOrderSetupModel : RequestHandler<GetWorkOrderSetupModel.Request, ReactResponseModel<WorkOrderSetupModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetWorkOrderSetupModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private ReactResponseModel<WorkOrderSetupModel> Get(string jurisdictionLetterDefaultId)
        {
            var jurisdictionLetterDefault = _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(jurisdictionLetterDefaultId);
            if (jurisdictionLetterDefault is null)
            {
                return new ReactResponseModel<WorkOrderSetupModel>
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<RavenJurisdictionLetterDefault>(jurisdictionLetterDefaultId)
                };
            }

            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(jurisdictionLetterDefault.JurisdictionKey);
            if (jurisdiction is null)
            {
                return new ReactResponseModel<WorkOrderSetupModel>
                {
                    Alert = jurisdictionAlert
                };
            }

            var jurisdictionDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.Key); // could be null
            if (jurisdictionDefault is null)
            {
                return new ReactResponseModel<WorkOrderSetupModel>
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<RavenJurisdictionMassMailDefault>(jurisdiction.Key)
                };
            }

            var letterTemplate = _mediator.TryGetLetterTemplate(jurisdictionLetterDefault.LetterTemplateId);
            if (letterTemplate is null)
            {
                return new ReactResponseModel<WorkOrderSetupModel>
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<RavenLetterTemplate>(jurisdictionLetterDefault.LetterTemplateId)
                };
            }

            var initial = _mediator.Send(new GetJurisdictionLetterDefaultInitialModel.Request(jurisdiction.Key)).Result;

            var currentDateTime = _mediator.CurrentDateTime();
            var currentYear = currentDateTime.Year;

            var model = new WorkOrderSetupModel();
            model.JurisdictionLetterDefaultId = jurisdictionLetterDefaultId;

            // new fields -- alphabetical
            var letterDate = GetLetterDate(currentDateTime);
            model.AggregateTaxDueByOwner = true;
            model.CalculationMonth = currentDateTime.Month.ToString();
            model.CalculationYear = currentYear.ToString();
            model.CorrectionNotice = false;
            model.CurrentYear = (currentYear - 1).ToString();
            model.FilterBySubjurisdiction = RequireExcludeNone.GetDefault().Key;
            model.RequireExcludeAccountsSubjurisdictions = new List<string>();
            model.IncludeInvalidNames = false;
            model.LetterDate = letterDate.ToIso8601String();
            model.Returns = IncludeExcludeOnly.Exclude.Key;
            model.TaxAmountGreaterThan = 5.00m.ToString();
            model.TaxAmountLessThan = "";
            model.TaxAmountType = MassMailTaxType.GetDefault().Key;

            // from jurisdiction -- alphabetical
            model.BranchOfficeName = jurisdiction.BranchOffice?.Name;
            model.CollectorName = jurisdiction.TaxCollectorName;
            model.CollectorNameAndTitle = jurisdiction.TaxCollectorName is null ? "" : jurisdiction.TaxCollectorName + (!(jurisdiction.TaxCollectorTitle is null) ? ", " + jurisdiction.TaxCollectorTitle : "");
            model.CountyName = jurisdiction.County.Name;
            if (!(jurisdiction.DataLoadFileDate is null))
            {
                var cutOffDate = jurisdiction.DataLoadFileDate.Value;
                model.CutoffDate = GetCutoffDate(cutOffDate).ToIso8601String();
            }
            model.Dataloads = GetDataloadListModel(jurisdiction);
            model.FieldOfficeName = jurisdiction.FieldOffice?.Name;
            model.JurisdictionCode = jurisdiction.Key;
            model.JurisdictionName = jurisdiction.ContractSortName;
            model.LegalAssistantName = jurisdiction.LegalAssistant?.Name; // Mass Mail Contact
            model.SigningAttorneyName = jurisdiction.SigningAttorney?.Name;
            model.Subjurisdictions = jurisdiction.Subjurisdictions.Where(x => x.IsClient && x.Active && x.IsSelectForProcessing).Select(x => x.Key).ToArray();

            // from Jurisdiction Default -- alphabetical
            model.ContactEmail = jurisdictionDefault.MassMailEmail;
            model.ContactFax = jurisdictionDefault.MassMailFaxInfo;
            model.ContactName = jurisdictionDefault.MassMailContactName;
            model.ContactPhone = jurisdictionDefault.MassMailPhoneInfo;
            model.ContactType = jurisdictionDefault.MassMailContactType;
            model.Instructions = jurisdictionDefault.MassMailInstructions;
            model.LetterName = jurisdictionDefault.LetterName;
            model.LetterNameSpanish = jurisdictionDefault.LetterNameSpanish;
            model.PayName = jurisdictionDefault.PayName;

            // from Jurisdiction Letter Defaults - alphabetical
            model.ElectronicPayment = jurisdictionLetterDefault.UseElectronicPayment ? jurisdictionDefault.CreditCardStatement : "";
            model.ElectronicPaymentSpanish = jurisdictionLetterDefault.UseElectronicPaymentSpanish ? jurisdictionDefault.CreditCardStatementSpanish : "";
            // ReSharper disable once PossibleNullReferenceException
            model.LetterPhone = initial.Item.LetterPhoneNumberList.FirstOrDefault(x => x.PhoneType == jurisdictionLetterDefault.SelectedLetterPhoneNumberType)?.Phone ?? ""; // Mailout Details 
            var reactLetterheadAddress = initial.Item.LetterheadAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefault.SelectedLetterheadAddressType)?.Address;
            model.LetterheadAddress = _mediator.Send(new ConvertToRequestUsAddressModel.Request(reactLetterheadAddress)).Result;
            model.MinimumTaxAmount = jurisdictionLetterDefault.MinimumTaxAmount.ToString();
            model.NumberOfMonths = jurisdictionLetterDefault.NumberOfMonths.ToString();
            model.PayInPerson = jurisdictionLetterDefault.UsePayInPerson ? jurisdictionDefault.PayInPersonStatement : "";
            model.PayInPersonSpanish = jurisdictionLetterDefault.UsePayInPersonSpanish ? jurisdictionDefault.PayInPersonStatementSpanish : "";
            model.PaymentInformation = jurisdictionLetterDefault.UsePaymentInformation ? jurisdictionDefault.PaymentInfo : "";
            model.PaymentInformationSpanish = jurisdictionLetterDefault.UsePaymentInformationSpanish ? jurisdictionDefault.PaymentInfoSpanish : "";
            var reactReturnAddress = initial.Item.ReturnAddressList.FirstOrDefault(x => x.OfficeType == jurisdictionLetterDefault.SelectedReturnAddressType)?.Address;
            model.ReturnAddress = _mediator.Send(new ConvertToRequestUsAddressModel.Request(reactReturnAddress)).Result;
            model.SpecialParagraph1 = jurisdictionLetterDefault.UseSpecialParagraph1 ? jurisdictionDefault.SpecialStatement1 : "";
            model.SpecialParagraph1Spanish = jurisdictionLetterDefault.UseSpecialParagraph1Spanish ? jurisdictionDefault.SpecialStatement1Spanish : "";
            model.SpecialParagraph2 = jurisdictionLetterDefault.UseSpecialParagraph2 ? jurisdictionDefault.SpecialStatement2 : "";
            model.SpecialParagraph2Spanish = jurisdictionLetterDefault.UseSpecialParagraph2Spanish ? jurisdictionDefault.SpecialStatement2Spanish : "";

            // from Letter Template - alphabetical
            model.ActiveSuits = letterTemplate.ActiveSuits;
            model.CannotHaveTaxesAfter = letterTemplate.CannotOweAnyTaxesAfter?.ToString();
            model.CannotHaveTaxesBefore = letterTemplate.CannotOweAnyTaxesBefore?.ToString();
            model.CurrentYearRequirement = letterTemplate.CurrentYearRequirement;
            model.DeadlineDate = GetDeadlineDate(letterTemplate, letterDate);

            model.HalfPayInclude = letterTemplate.HalfPay;
            model.HalfPayType = letterTemplate.HalfPayType;
            model.IncludeBankruptcyAccounts = letterTemplate.IncludeBankruptcyAccounts;
            model.IncludeSpanish = letterTemplate.IncludeSpanish;
            model.Judgments = letterTemplate.Judgments;
            model.LetterTemplateName = letterTemplate.Name;
            model.MaxAccounts = letterTemplate.MaxNumberOfAccountsPerLetter?.ToString();
            model.MobileHomeTaxAfter = letterTemplate.MobileHomePropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.MobileHomeTaxBefore = letterTemplate.MobileHomePropertyTypeCannotOweAnyTaxesBefore?.ToString();
            model.MostRecentTaxesAfter = letterTemplate.MostRecentTaxesMustBeAfter?.ToString();
            model.NonDelinquentTaxRecords = letterTemplate.IncludeNonDelinquentTaxRecords;
            model.NotSubjectToAttorneyFees = letterTemplate.IncludeNotSubjectToAttorneyFees;
            model.OilTaxAfter = letterTemplate.OilPropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.OilTaxBefore = letterTemplate.OilPropertyTypeCannotOweAnyTaxesBefore?.ToString();
            model.OtherTaxAfter = letterTemplate.OtherPropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.OtherTaxBefore = letterTemplate.OtherPropertyTypeCannotOweAnyTaxesBefore?.ToString();
            model.PersonalTaxAfter = letterTemplate.PersonalPropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.PersonalTaxBefore = letterTemplate.PersonalPropertyTypeCannotOweAnyTaxesBefore?.ToString();
            model.PriorYearRequirement = letterTemplate.PriorYearRequirement;
            model.PropertyTypes = !(letterTemplate.PropertyAccountTypes is null) ? letterTemplate.PropertyAccountTypes.ToArray() : Array.Empty<string>();
            model.QuarterPayInclude = letterTemplate.QuarterPay;
            model.QuarterPayType = letterTemplate.QuarterPayType;
            model.RealTaxAfter = letterTemplate.RealPropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.RealTaxBefore = letterTemplate.RealPropertyTypeCannotOweAnyTaxesBefore?.ToString();
            model.RenkimLetterCode = letterTemplate.RenkimLetterCode;
            model.SpecificYearSelection = letterTemplate.SpecificYearSelection;
            model.TaxCodeDate = letterTemplate.TaxCodeDate;
            model.TaxCodeYear = letterTemplate.TaxCodeYear;
            model.TaxYearBegin = letterTemplate.FilterTaxRecordsStartYear?.ToString();
            model.TaxYearEnd = letterTemplate.FilterTaxRecordsEndYear?.ToString();
            model.TaxYearFilterType = letterTemplate.TaxRecordFilterType;
            model.UnknownTaxAfter = letterTemplate.UnknownPropertyTypeMostRecentTaxesMustBeAfter?.ToString();
            model.UnknownTaxBefore = letterTemplate.UnknownPropertyTypeCannotOweAnyTaxesBefore?.ToString();

            // combined jurisdiction default and letter template 
            var letterAndJurisdictionHolds = (jurisdictionDefault.HoldKeys ?? new List<string>()).Concat(letterTemplate.HoldKeys ?? new List<string>()).Distinct().ToArray();
            model.Holds = letterAndJurisdictionHolds;

            return new ReactResponseModel<WorkOrderSetupModel>(model, Alert.Empty());
        }

        private static ListModel GetDataloadListModel(Jurisdiction jurisdiction)
        {
            var options = new List<ListItem>();
            if (jurisdiction.HasDataloadKey)
            {
                options.Add(new ListItem(jurisdiction.DataloadName, jurisdiction.DataloadName));
            }

            if (!string.IsNullOrEmpty(jurisdiction.OneOffDataLoadKey))
            {
                options.Add(new ListItem(jurisdiction.OneOffDataloadName, jurisdiction.OneOffDataloadName));
            }

            return new ListModel(options);
        }

        public static DateTime GetLetterDate(DateTime currentDateTime)
        {

            var letterDate = currentDateTime.AddDays(2);

            if (letterDate.DayOfWeek == DayOfWeek.Saturday)
            {
                letterDate = letterDate.AddDays(2);
            }

            if (letterDate.DayOfWeek == DayOfWeek.Sunday)
            {
                letterDate = letterDate.AddDays(1);
            }

           
            return letterDate;
        }

        public static string GetDeadlineDate(RavenLetterTemplate letterTemplate, DateTime letterDate)
        {
            if (letterTemplate.CalculateDeadlineDate)
            {
                var twoWeeks = letterDate.AddDays(14);
                var endOfMonth = GetLastDayOfMonth(letterDate);
                var farthestOut = twoWeeks > endOfMonth ? twoWeeks : endOfMonth;
                return farthestOut.ToIso8601String();
            }

            return letterTemplate.DeadlineDate;
        }

        private static DateTime GetLastDayOfMonth(DateTime letterDate)
        {
            // set deadline date as the last day of the month
            var daysInMonth = DateTime.DaysInMonth(letterDate.Year, letterDate.Month);
            return new DateTime(letterDate.Year, letterDate.Month, daysInMonth, 0, 0, 0, DateTimeKind.Local);
        }

        private static DateTime GetCutoffDate(DateTime dataloadFileDate)
        {
            // set cut off date as the previous business day
            switch (dataloadFileDate.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    return dataloadFileDate.AddDays(-3);
                case DayOfWeek.Sunday:
                    return dataloadFileDate.AddDays(-2);
            }

            return dataloadFileDate.AddDays(-1);
        }

        protected override ReactResponseModel<WorkOrderSetupModel> Handle(Request request)
        {
            return Get(request.JurisdictionLetterDefaultId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderSetupModel>>
        {
            public Request(string jurisdictionLetterDefaultId)
            {
                JurisdictionLetterDefaultId = jurisdictionLetterDefaultId;
            }

            public string JurisdictionLetterDefaultId { get; set; }
        }
    }
}