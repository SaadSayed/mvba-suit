using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using User = SuitSystem.Core.Domain.User;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateMassMail : RequestHandler<GenerateMassMail.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _messageRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateMassMail(
            IMediator mediator,
            IRavenDbMessageRepository messageRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _messageRepository = messageRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Generate(IHaveMassMailFields requestModel)
        {
            var workOrder = _mediator.TryGetWorkOrderByWorkOrderNumber(requestModel.WorkOrderNumber);
            if (workOrder is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenWorkOrder>(requestModel.WorkOrderNumber);
            }

            var taxMin = requestModel.TaxMin.TryGetDollarAmount(); // checked
            var taxMax = requestModel.TaxMax.TryGetDollarAmount(); // checked
            if (taxMin > taxMax)
            {
                return Alert.Failure("TaxMin cannot be greater than TaxMax");
            }

            if (!(requestModel.BatchId is null) && _mediator.TryGetBatch(requestModel.BatchId) is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenBatch>(requestModel.BatchId);
            }

            var jurisdiction = _mediator.GetJurisdiction(workOrder.JurisdictionCode);
            var subjurisdictionLookup = jurisdiction.Subjurisdictions.ToDictionary(x => x.Key);
            if (!(workOrder.SelectedSubjurisdictionKeys is null))
            {
                var badSubjurisdictionKeys = workOrder.SelectedSubjurisdictionKeys.Where(x => !subjurisdictionLookup.ContainsKey(x)).ToList();
                if (badSubjurisdictionKeys.Any())
                {
                    return Alert.Failure("The following subjurisdictions are no longer associated with this jurisdiction: " + badSubjurisdictionKeys.CombineAsEnglishSentence());
                }

                var selectedSubjurisdictions = workOrder.SelectedSubjurisdictionKeys.Select(x => subjurisdictionLookup[x]).ToList();
                var inactiveSubjurisdictions = selectedSubjurisdictions.Where(x => !x.Active).ToList();
                if (inactiveSubjurisdictions.Any())
                {
                    return Alert.Failure("Cannot mail on inactive subjurisdictions: " + inactiveSubjurisdictions.Select(x=>x.ContractSortName).ToList().CombineAsEnglishSentence());
                }
            }
            if (!(workOrder.RequireExcludeAccountsSubjurisdictionKeys is null))
            {
                var badSubjurisdictionKeys = workOrder.RequireExcludeAccountsSubjurisdictionKeys.Where(x => !subjurisdictionLookup.ContainsKey(x)).ToList();
                if (badSubjurisdictionKeys.Any())
                {
                    return Alert.Failure("The following Filter subjurisdictions are no longer associated with this jurisdiction: " + badSubjurisdictionKeys.CombineAsEnglishSentence());
                }

                if (RequireExcludeNone.GetFor(workOrder.RequireExcludeAccountsWithSelectedSubjurisdictions) == RequireExcludeNone.Require)
                {
                    var selectedSubjurisdictions = workOrder.RequireExcludeAccountsSubjurisdictionKeys.Select(x => subjurisdictionLookup[x]).ToList();
                    var inactiveSubjurisdictions = selectedSubjurisdictions.Where(x => !x.Active).ToList();
                    if (inactiveSubjurisdictions.Any())
                    {
                        return Alert.Failure("Cannot require inactive subjurisdictions: " + inactiveSubjurisdictions.Select(x => x.ContractSortName).ToList().CombineAsEnglishSentence());
                    }
                }
            }

            if (requestModel.Dataload == jurisdiction.OneOffDataloadName &&
                jurisdiction.OneOffDataLoadKey != Jurisdiction.DataloadStatus_Offline &&
                jurisdiction.OneOffDataLoadKey != Jurisdiction.DataloadStatus_Purged &&
                !(jurisdiction.OneOffDataLoadFileDate is null) ||
                requestModel.Dataload == jurisdiction.DataLoadFileName &&
                jurisdiction.DataLoadKey != Jurisdiction.DataloadStatus_Offline &&
                jurisdiction.DataLoadKey != Jurisdiction.DataloadStatus_Purged &&
                !(jurisdiction.DataLoadFileDate is null))
            {
                // pass
            }
            else
            {
                return Alert.Failure("The jurisdiction's current dataload is not '" + requestModel.Dataload + "'");
            }

            var queryModel = _mediator.Send(new GetSubstantialListQueryModelFromMassMailReportRequestModel.Request(jurisdiction, workOrder, taxMin, taxMax, requestModel.TaxType)).Result;
            if (queryModel.TaxRecordFilterType == TaxYearFilterType.BetweenYearsInclusive)
            {
                if (queryModel.YearRangeFrom is null && queryModel.YearRangeTo is null)
                {
                    return Alert.Warning("Please enter a start and/or end year for tax records to include.", 422);
                }
            }

            var directory = EnsureOutputDirectory(jurisdiction);
            var user = _mediator.CurrentUser();
            var request = GetMassMailGenerationRequestMessage(requestModel, queryModel, directory, jurisdiction, user, _mediator.CurrentDateTime(), workOrder);
            if (MassMailRunType.GetFor(request.Options.RunType) == MassMailRunType.Run)
            {
                workOrder.HasFirstRun = true;
                _ravenDbSaveService.Save(workOrder);
            }

            _messageRepository.Save(request, user.LoginName, optionalFileName:"GenerateMassMail_" + jurisdiction.JurisdictionCode);
            return Alert.Success("Your mass mailing has been queued.");
        }

        public static GenerateMassMailReportAsync.Request GetMassMailGenerationRequestMessage(IHaveMassMailFields request, IRangeQueryModel queryModel, string directory, Jurisdiction jurisdiction, User user, DateTime currentDateTime, RavenWorkOrder workOrder)
        {
            var options = new MassMailReportOptions();
            // alphabetical
            options.AccountsWithNoAttorneyFees = workOrder.IncludeNotSubjectToAttorneyFees ? IncludeExcludeOptions.Include.Key : IncludeExcludeOptions.Exclude.Key;
            options.AggregateTaxDueByOwner = request.AggregateTaxDueByOwner;
            options.AlteringUserLoginName = user.LoginName;
            options.AmountDueRangeFrom = request.TaxMin.TryGetDollarAmount(); // checked
            options.AmountDueRangeTo = request.TaxMax.TryGetDollarAmount();   // checked
            options.AmountType = queryModel.AmountType?.Key;
            options.Bankruptcies = IncludeExcludeOptions.GetFor(workOrder.IncludeBankruptcyAccounts).Key;
            options.BatchKey = request.BatchId;
            options.CalculationMonth = workOrder.CalculationMonth;
            options.CalculationYear = workOrder.CalculationYear;
            options.CanceledTaxRecords = IncludeExcludeOptions.Exclude.Key;
            options.CannotOweAnyTaxesAfter = workOrder.CannotOweAnyTaxesAfter;
            options.CannotOweAnyTaxesBefore = workOrder.CannotOweAnyTaxesBefore;
            options.CurrentDateTime = currentDateTime;
            options.CurrentYear = workOrder.CurrentYear;
            options.CurrentYearRequirement = workOrder.CurrentYearRequirement;
            options.FileFormat = MassMailFileFormat.GetFor(request.FileFormat).OrDefault().Key;
            if (!string.IsNullOrEmpty(workOrder.HalfPayType))
            {
                options.HalfPayType = AccountsOrTaxRecords.GetFor(workOrder.HalfPayType).Key;
                options.HalfPays = IncludeExcludeOnly.GetFor(workOrder.HalfPay).Key;
            }
            else
            {
                options.HalfPayType = AccountsOrTaxRecords.Accounts.Key;
                options.HalfPays = IncludeExcludeOnly.Exclude.Key;
            }

            options.HoldKeys = workOrder.HoldKeys?.ToList() ?? new List<string>();
            options.InsolventTaxRecords = IncludeExcludeOnly.Exclude.Key;
            options.InvalidNames = workOrder.IncludeInvalidNames ? IncludeExcludeOptions.Include.Key : IncludeExcludeOptions.Exclude.Key;
            if (!string.IsNullOrEmpty(workOrder.Judgments))
            {
                options.Judgments = IncludeExcludeOnly.GetFor(workOrder.Judgments).Key;
            }
            else
            {
                options.Judgments = IncludeExcludeOnly.Exclude.Key;
            }

            options.JurisdictionKey = workOrder.JurisdictionCode;
            options.MobileHomePropertyTypeCannotOweAnyTaxesBefore = workOrder.MobileHomePropertyTypeCannotOweAnyTaxesBefore;
            options.MobileHomePropertyTypeMostRecentTaxesMustBeAfter = workOrder.MobileHomePropertyTypeMostRecentTaxesMustBeAfter;
            options.MostRecentTaxesMustBeAfter = workOrder.MostRecentTaxesMustBeAfter;
            options.NonDelinquent = IncludeExcludeOptions.GetFor(GetSubstantialListQueryModelFromMassMailReportRequestModel.GetIncludeNonDelinquent(workOrder)).Key;
            options.OilPropertyTypeCannotOweAnyTaxesBefore = workOrder.OilPropertyTypeCannotOweAnyTaxesBefore;
            options.OilPropertyTypeMostRecentTaxesMustBeAfter = workOrder.OilPropertyTypeMostRecentTaxesMustBeAfter;
            options.OtherPropertyTypeCannotOweAnyTaxesBefore = workOrder.OtherPropertyTypeCannotOweAnyTaxesBefore;
            options.OtherPropertyTypeMostRecentTaxesMustBeAfter = workOrder.OtherPropertyTypeMostRecentTaxesMustBeAfter;
            options.OutputDirectory = directory;
            options.PaidTaxRecords = IncludeExcludeOptions.Exclude.Key;
            options.PersonalPropertyTypeCannotOweAnyTaxesBefore = workOrder.PersonalPropertyTypeCannotOweAnyTaxesBefore;
            options.PersonalPropertyTypeMostRecentTaxesMustBeAfter = workOrder.PersonalPropertyTypeMostRecentTaxesMustBeAfter;
            options.PriorYearRequirement = workOrder.PriorYearRequirement;
            options.PropertyTypes = workOrder.PropertyAccountTypes?.ToList() ?? new List<string>();
            if (!string.IsNullOrEmpty(workOrder.QuarterPay))
            {
                options.QuarterPayType = AccountsOrTaxRecords.GetFor(workOrder.QuarterPayType).Key;
                options.QuarterPays = IncludeExcludeOnly.GetFor(workOrder.QuarterPay).Key;
            }
            else
            {
                options.QuarterPays = IncludeExcludeOnly.Exclude.Key;
                options.QuarterPayType = AccountsOrTaxRecords.Accounts.Key;
            }

            options.RealPropertyTypeCannotOweAnyTaxesBefore = workOrder.RealPropertyTypeCannotOweAnyTaxesBefore;
            options.RealPropertyTypeMostRecentTaxesMustBeAfter = workOrder.RealPropertyTypeMostRecentTaxesMustBeAfter;
            options.ReportComments = request.ReportComments;
            options.RequireExcludeAccountsSubjurisdictionKeys = workOrder.RequireExcludeAccountsSubjurisdictionKeys;
            options.RequireExcludeAccountsWithSelectedSubjurisdictions = workOrder.RequireExcludeAccountsWithSelectedSubjurisdictions;
            if (!string.IsNullOrEmpty(workOrder.Returns))
            {
                options.Returns = IncludeExcludeOnly.GetFor(workOrder.Returns).Key;
            }
            else
            {
                options.Returns = IncludeExcludeOnly.Exclude.Key;
            }

            options.RunType = request.RunType;
            options.SelectSubjurisdictions = workOrder.SelectedSubjurisdictionKeys?.Any() == true;
            options.SpecificYearSelection = workOrder.SpecificYearSelection;
            options.SubjurisdictionKeys = workOrder.SelectedSubjurisdictionKeys?.ToList() ?? new List<string>();
            if (!string.IsNullOrEmpty(workOrder.ActiveSuits))
            {
                options.Suits = IncludeExcludeOnly.GetFor(workOrder.ActiveSuits).Key;
            }
            else
            {
                options.Suits = IncludeExcludeOnly.Exclude.Key;
            }

            options.TaxRecordFilterType = workOrder.TaxRecordFilterType;
            options.UnknownPropertyTypeCannotOweAnyTaxesBefore = workOrder.UnknownPropertyTypeCannotOweAnyTaxesBefore;
            options.UnknownPropertyTypeMostRecentTaxesMustBeAfter = workOrder.UnknownPropertyTypeMostRecentTaxesMustBeAfter;
            options.YearRangeFrom = TaxYearFilterType.GetFor(workOrder.TaxRecordFilterType) == TaxYearFilterType.BetweenYearsInclusive ? workOrder.FilterTaxRecordsStartYear : null;
            options.YearRangeTo = TaxYearFilterType.GetFor(workOrder.TaxRecordFilterType) == TaxYearFilterType.BetweenYearsInclusive ? workOrder.FilterTaxRecordsEndYear : null;
            options.ZeroDueAccounts = IncludeExcludeOptions.Include.Key; 
            // alphabetical

            if (workOrder.RequireExcludeAccountsWithSelectedSubjurisdictions == RequireExcludeNone.Require.Key)
            {
                options.RequireExcludeAccountsWithSelectedSubjurisdictions = IncludeExcludeOnly.Only.Key;
            }
            else if (workOrder.RequireExcludeAccountsWithSelectedSubjurisdictions == IncludeExcludeOnly.Exclude.Key)
            {
                options.RequireExcludeAccountsWithSelectedSubjurisdictions = IncludeExcludeOnly.Exclude.Key;
            }
            else
            {
                options.RequireExcludeAccountsWithSelectedSubjurisdictions = null;
            }

            // ReSharper disable once PossibleNullReferenceException
            if (request.Dataload == jurisdiction.OneOffDataloadName &&
                !(jurisdiction.OneOffDataLoadFileDate is null))
            {
                options.DataLoadEvent = new DataLoadEvent
                {
                    DataLoadDate = jurisdiction.OneOffDataLoadFileDate.Value,
                    FileDate = jurisdiction.OneOffDataLoadFileDate.Value,
                    FileName = jurisdiction.OneOffDataLoadFileName,
                    DataloadKey = jurisdiction.OneOffDataLoadKey
                };
            }
            else if (request.Dataload == jurisdiction.DataLoadFileName &&
                     !(jurisdiction.DataLoadFileDate is null))
            {
                options.DataLoadEvent = new DataLoadEvent
                {
                    DataLoadDate = jurisdiction.DataLoadFileDate.Value,
                    FileDate = jurisdiction.DataLoadFileDate.Value,
                    FileName = jurisdiction.DataLoadFileName,
                    DataloadKey = jurisdiction.HasDataloadKey ? jurisdiction.DataLoadKey : null
                };
            }

            var asyncRequest = new GenerateMassMailReportAsync.Request(
                currentDateTime,
                request.WorkOrderNumber,
                options
            );

            return asyncRequest;
        }

        private string EnsureOutputDirectory(Jurisdiction jurisdiction)
        {
            var massMailingBaseDirectory = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.MassMailDirectory);
            _mediator.Send(new CreateDirectory.Request(massMailingBaseDirectory)).Wait();

            var massMailDirectoryForThisJurisdiction = Path.Combine(massMailingBaseDirectory, jurisdiction.JurisdictionCode);
            _mediator.Send(new CreateDirectory.Request(massMailDirectoryForThisJurisdiction)).Wait();

            return massMailDirectoryForThisJurisdiction;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveMassMailFields
        {
            [TsNotNull]
            public string WorkOrderNumber { get; set; } = "";
            [TsNotNull]
            public string Dataload { get; set; } = "";
            [TsNull]
            public string BatchId { get; set; }
            public string RunType { get; set; }
            [TsNull]
            public string TaxType { get; set; }
            [TsNull]
            public string TaxMin { get; set; }
            [TsNull]
            public string TaxMax { get; set; }
            public bool AggregateTaxDueByOwner { get; set; }
            [TsNull]
            public string ReportComments { get; set; }
            [TsNull]
            public string FileFormat { get; set; }
        }
    }
}