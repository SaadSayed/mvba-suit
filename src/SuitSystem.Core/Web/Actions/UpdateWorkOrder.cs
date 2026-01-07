using System.Collections.Generic;
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class UpdateWorkOrder : RequestHandler<UpdateWorkOrder.Request, ReactResponseModel<WorkOrderModel>>
    {
        private const string WorkOrderWasUpdated = "Work order was updated.";
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravendbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateWorkOrder(
            IRavenDbSaveService ravendbSaveService,
            IMediator mediator)
        {
            _ravendbSaveService = ravendbSaveService;
            _mediator = mediator;
        }

        private ReactResponseModel<WorkOrderModel> Update(Request request)
        {
            var workOrder = _mediator.GetWorkOrderByWorkOrderNumber(request.Id); // checked

            var populateAlert = _mediator.Send(new PopulateRavenWorkOrder.Request(request, workOrder)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<WorkOrderModel>(null, populateAlert);
            }

            workOrder.Comments = request.Comments;
            workOrder.LetterDate = null;
            if (!string.IsNullOrEmpty(request.LetterDate))
            {
                var (date, dateAlert) = request.LetterDate.TryGetDateOrAlert("Letter Date");
                if (date is null)
                {
                    return new ReactResponseModel<WorkOrderModel>(null, dateAlert);
                }
                workOrder.LetterDate = date;
            }

            workOrder.CutOffDate = null;
            if (!string.IsNullOrEmpty(request.CutoffDate))
            {
                var (date, dateAlert) = request.CutoffDate.TryGetDateOrAlert("Cutoff Date");
                if (date is null)
                {
                    return new ReactResponseModel<WorkOrderModel>(null, dateAlert);
                }
                workOrder.CutOffDate = date;
            }

            workOrder.DateMailed = null;
            if (!string.IsNullOrEmpty(request.DateMailed))
            {
                var date = request.DateMailed.ToDateTime(); // checked
                workOrder.DateMailed = date.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            _ravendbSaveService.Save(workOrder);
            var response = new ReactResponseModel<WorkOrderModel>
            {
                Item = _mediator.Send(new ConvertToWorkOrderModel.Request(workOrder)).Result,
                Alert = Alert.Success(WorkOrderWasUpdated)
            };
            return response;
        }

        protected override ReactResponseModel<WorkOrderModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderModel>(null, alert);
            }
            var response = new ReactResponseModel<WorkOrderModel>();
            if (!CreateWorkOrder.IsValid(request, response))
            {
                return response;
            }
            return Update(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderModel>>, IHaveUpdateWorkOrderFields
        {
            public Request()
            {
                Holds = new List<string>();
                PropertyTypes = new List<string>();
                Subjurisdictions = new List<string>();
                RequireExcludeAccountsSubjurisdictions = new List<string>();
                PropertyTypes = new List<string>();
            }

            [TsNull]
            public string TaxCodeDate { get; set; }

            public IList<string> PropertyTypes { get; set; }
            public bool IncludeBankruptcyAccounts { get; set; }
            [TsNull]
            public string TaxYearFilterType { get; set; } // TaxYearType

            [TsNull]
            public string TaxYearBegin { get; set; }

            [TsNull]
            public string TaxYearEnd { get; set; }


            public bool SpecificYearSelection { get; set; }
            [TsNull]
            public string PriorYearRequirement { get; set; } // OptionMustMustNotMay | null;
            [TsNull]
            public string CurrentYearRequirement { get; set; } // OptionMustMustNotMay | null;


            [TsNull]
            public string CannotHaveTaxesBefore { get; set; }
            [TsNull]
            public string CannotHaveTaxesAfter { get; set; }
            [TsNull]
            public string MostRecentTaxesAfter { get; set; }


            [TsNull]
            public string RealTaxBefore { get; set; }
            [TsNull]
            public string RealTaxAfter { get; set; }
            [TsNull]
            public string PersonalTaxBefore { get; set; }
            [TsNull]
            public string PersonalTaxAfter { get; set; }
            [TsNull]
            public string OilTaxBefore { get; set; }
            [TsNull]
            public string OilTaxAfter { get; set; }
            [TsNull]
            public string MobileHomeTaxBefore { get; set; }
            [TsNull]
            public string MobileHomeTaxAfter { get; set; }
            [TsNull]
            public string OtherTaxBefore { get; set; }
            [TsNull]
            public string OtherTaxAfter { get; set; }
            [TsNull]
            public string UnknownTaxBefore { get; set; }
            [TsNull]
            public string UnknownTaxAfter { get; set; }
            public string Returns { get; set; }
            public bool IncludeInvalidNames { get; set; }
            public bool NotSubjectToAttorneyFees { get; set; }
            public IList<string> Holds { get; set; }

            public RequestUsAddressModel ReturnAddress { get; set; }
            public RequestUsAddressModel LetterheadAddress { get; set; }
            [TsNotNull]
            public string LetterPhone { get; set; }
            public bool CorrectionNotice { get; set; }
            [TsNotNull]
            public string Id { get; set; }
            [TsNull]
            public string Comments { get; set; }

            public string FilterBySubjurisdiction { get; set; }
            public IList<string> RequireExcludeAccountsSubjurisdictions { get; set; }
            [TsNotNull]
            public string HalfPayType { get; set; }
            [TsNotNull]
            public string HalfPayInclude { get; set; }
            [TsNotNull]
            public string QuarterPayType { get; set; }
            public bool NonDelinquentTaxRecords { get; set; }
            [TsNotNull]
            public string QuarterPayInclude { get; set; }
            [TsNotNull]
            public string ActiveSuits { get; set; }
            [TsNotNull]
            public string Judgments { get; set; }
            [TsNull]
            public string TaxCodeYear { get; set; }
            public string CalculationMonth { get; set; }
            public string CalculationYear { get; set; }

            [TsNull]
            public string DeadlineDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
            public string CutoffDate { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
            public string LetterDate { get; set; }
            public IList<string> Subjurisdictions { get; set; }
            public string NumberOfMonths { get; set; }
            [TsNull]
            public string LetterName { get; set; }
            [TsNotNull]
            public string PayName { get; set; }
            [TsNull]
            public string PaymentInformation { get; set; }
            [TsNull]
            public string ElectronicPayment { get; set; }
            [TsNull]
            public string PayInPerson { get; set; }
            [TsNull]
            public string SpecialParagraph1 { get; set; }
            [TsNull]
            public string SpecialParagraph2 { get; set; }
            [TsNull]
            public string LetterNameSpanish { get; set; }
            [TsNull]
            public string PaymentInformationSpanish { get; set; }
            [TsNull]
            public string ElectronicPaymentSpanish { get; set; }
            [TsNull]
            public string PayInPersonSpanish { get; set; }
            [TsNull]
            public string SpecialParagraph1Spanish { get; set; }
            [TsNull]
            public string SpecialParagraph2Spanish { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
            public string DateMailed { get; set; }
        }
    }
}