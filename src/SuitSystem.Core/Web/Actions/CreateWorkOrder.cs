using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class CreateWorkOrder : RequestHandler<CreateWorkOrder.Request, ReactResponseModel<WorkOrderModel>>
    {
        private const string WorkOrderWasSaved = "Work order was saved.";
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravendbSaveService;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateWorkOrder(
            IRavenDbSaveService ravendbSaveService,
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _ravendbSaveService = ravendbSaveService;
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private string GetNewWorkOrderNumber(string jurisdictionCode)
        {
            var now = _mediator.CurrentDateTime();
            var newWorkOrderNumber = $"{jurisdictionCode}_{now:yyyyMMdd}_{now:HHmm}";
            if (!(_mediator.TryGetWorkOrderByWorkOrderNumber(newWorkOrderNumber) is null))
            {
                newWorkOrderNumber = $"{jurisdictionCode}_{now:yyyyMMdd}_{now:HHmmss}";
                while (!(_mediator.TryGetWorkOrderByWorkOrderNumber(newWorkOrderNumber) is null))
                {
                    newWorkOrderNumber = $"{jurisdictionCode}_{now:yyyyMMdd}_{now:HHmmss}_{new Random().Next()}";
                }
            }

            return newWorkOrderNumber;
        }

        private ReactResponseModel<WorkOrderModel> Save(string requestJurisdictionLetterDefaultId)
        {
            var response = new ReactResponseModel<WorkOrderModel>();
            var jurisdictionLetterDefault = _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(requestJurisdictionLetterDefaultId);
            if (jurisdictionLetterDefault is null)
            {
                response.Alert = Alert.GetIdInvalidForTypeAlert<RavenJurisdictionLetterDefault>(requestJurisdictionLetterDefaultId);
                return response;
            }

            var setupResult = _mediator.Send(new GetWorkOrderSetupModel.Request(requestJurisdictionLetterDefaultId)).Result;
            if (setupResult.Alert.IsError())
            {
                return new ReactResponseModel<WorkOrderModel>(null, setupResult.Alert);
            }

            var workOrder = new RavenWorkOrder();
            var setupModel = setupResult.Item;

            var populateAlert = _mediator.Send(new PopulateRavenWorkOrder.Request(setupModel, workOrder)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<WorkOrderModel>(null, populateAlert);
            }

            var jurisdiction = _mediator.GetJurisdiction(jurisdictionLetterDefault.JurisdictionKey);
            workOrder.JurisdictionLetterDefaultId = requestJurisdictionLetterDefaultId;
            workOrder.JurisdictionName = jurisdiction.ContractSortName;
            workOrder.JurisdictionCode = jurisdiction.JurisdictionCode;
            // ReSharper disable once PossibleNullReferenceException
            workOrder.CalculationMonth = setupModel.CalculationMonth.ToInt32();
            var ravenLetterTemplate = _ravenDbRepository.Get<RavenLetterTemplate>(jurisdictionLetterDefault.LetterTemplateId);
            // ReSharper disable once PossibleNullReferenceException
            workOrder.LetterTemplate = ravenLetterTemplate.ControlNumber;
            var jurisdictionMassMailDefault = _ravenDbRepository.Get<RavenJurisdictionMassMailDefault>(jurisdiction.JurisdictionCode);
            workOrder.NumberOfLettersPerEnvelope = jurisdictionMassMailDefault?.NumberOfLettersPerEnvelope ?? 4;
            workOrder.Number = GetNewWorkOrderNumber(workOrder.JurisdictionCode);
            // ReSharper disable once PossibleNullReferenceException
            workOrder.TaxAmountGreaterThan = setupModel.TaxAmountGreaterThan.TryGetDollarAmount() ?? 0;

            workOrder.RequestDate = _mediator.CurrentDateTime().ConvertLocalToUTCDateTime();
            workOrder.CurrentYear = _mediator.CurrentDate().Year - 1;
            workOrder.RequestingUserLoginName = _mediator.CurrentUser().LoginName; // for now

            if (!string.IsNullOrEmpty(setupModel.LetterDate))
            {
                var (date, dateAlert) = setupModel.LetterDate.TryGetDateOrAlert("Letter Date");
                if (!date.HasValue)
                {
                    return new ReactResponseModel<WorkOrderModel>(null, dateAlert);
                }
                workOrder.LetterDate = date.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            workOrder.MinimumTaxAmount = setupModel.MinimumTaxAmount.TryGetDollarAmount();
            if (!string.IsNullOrEmpty(setupModel.CutoffDate))
            {

                var (date, dateAlert) = setupModel.CutoffDate.TryGetDateOrAlert("Cutoff Date");
                if (!date.HasValue)
                {
                    return new ReactResponseModel<WorkOrderModel>(null, dateAlert);
                }
                workOrder.CutOffDate = date.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            if (!string.IsNullOrEmpty(setupModel.DeadlineDate))
            {

                var (date, dateAlert) = setupModel.DeadlineDate.TryGetDateOrAlert("Deadline Date");
                if (!date.HasValue)
                {
                    return new ReactResponseModel<WorkOrderModel>(null, dateAlert);
                }
                workOrder.DeadlineDate = date.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            }

            workOrder.NumberOfAccountsPerLetter = int.TryParse(setupModel.MaxAccounts, out var maxAccounts) ? maxAccounts : 25;

            _ravendbSaveService.Save(workOrder);
            response.Item = _mediator.Send(new ConvertToWorkOrderModel.Request(workOrder)).Result;
            response.Alert = Alert.Success(WorkOrderWasSaved);
            return response;
        }

        public static bool IsValid(IHavePopulateWorkOrderFields request, IHaveAlert response)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();

            if (RequireExcludeNone.GetFor(request.FilterBySubjurisdiction) != RequireExcludeNone.None && request.RequireExcludeAccountsSubjurisdictions.Count == 0)
            {
                response.Alert = Alert.Failure("Subjurisdiction filter - you must select at least one subjurisdiction or choose 'None'");
                return false;
            }

            if (!string.IsNullOrEmpty(request.TaxCodeYear))
            {
                var (taxYear, taxYearAlert) = request.TaxCodeYear.TryGetYearOrAlert();
                if (taxYear is null)
                {
                    response.Alert = taxYearAlert;
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(request.NumberOfMonths))
            {
                if (!int.TryParse(request.NumberOfMonths, out var numberOfMonths))
                {
                    response.Alert = Alert.Failure("Invalid number of months: '" + request.NumberOfMonths + "'");
                    return false;
                }

                var minNumberOfMonths = GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Min();
                if (numberOfMonths < minNumberOfMonths)
                {
                    response.Alert = Alert.Failure($"Number of months cannot be less than {minNumberOfMonths}");
                    return false;
                }

                if (!GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Contains(numberOfMonths))
                {
                    response.Alert = Alert.Failure($"Number of months must be in the range {minNumberOfMonths}-{GetJurisdictionLetterDefaultInitialModel.NumberOfMonths.Max()}");
                    return false;
                }
            }

            if (string.IsNullOrEmpty(request.CalculationMonth))
            {
                response.Alert = Alert.Failure("Calculation month is required.");
                return false;
            }
            if (!int.TryParse(request.CalculationMonth, out var calculationMonth))
            {
                response.Alert = Alert.Failure("Calculation month must be an integer 1-12 '"+request.CalculationMonth+"'");
                return false;
            }

            var month = mediator.Send(new GetMonth.Request(calculationMonth)).Result;
            if (month is null)
            {
                response.Alert = Alert.Failure("Invalid calculation month '"+request.CalculationMonth+"'");
                return false;
            }

            return true;
        }

        protected override ReactResponseModel<WorkOrderModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<WorkOrderModel>(null, alert);
            }
            return Save(request.JurisdictionLetterDefaultId);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<WorkOrderModel>>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string JurisdictionLetterDefaultId { get; set; } = "";
        }
    }

    public interface IHaveWorkOrderOptionFields : IHaveSharedLetterTemplateFields, IHaveSharedJurisdictionDefaultFields
    {
        bool CorrectionNotice { get; }
        [NotNull, ValidationType(FieldValidationType.Month)]
        string CalculationMonth { get; } // 1 = January, etc
        [ValidationType(FieldValidationType.Year)]
        string CalculationYear { get; } // i.e. 2021
        [CanBeNull, ValidationType(FieldValidationType.Digits)]
        string NumberOfMonths { get; } // '1' |  '2' | '3'
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string TaxCodeDate { get; } // Date | null;
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string TaxCodeYear { get; } // IE: 2024
        [ValidationType(typeof(IncludeExcludeOnly))]
        string Returns { get; }
        bool IncludeInvalidNames { get; }
        [ValidationType(typeof(RequireExcludeNone))]
        string FilterBySubjurisdiction { get; }
        IList<string> RequireExcludeAccountsSubjurisdictions { get; }
        RequestUsAddressModel ReturnAddress { get; }
        RequestUsAddressModel LetterheadAddress { get; }
        [NotNull]
        string LetterPhone { get; }

        IList<string> Subjurisdictions { get; }
    }

    public interface IHavePopulateWorkOrderFields : IHaveWorkOrderOptionFields
    {
        [ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string DeadlineDate { get; set; } // Date;
    }
}