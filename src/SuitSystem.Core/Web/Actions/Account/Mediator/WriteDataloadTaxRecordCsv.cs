using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class WriteDataloadTaxRecordCsv : RequestHandler<WriteDataloadTaxRecordCsv.Request, Alert>
    {
        public const string SessionKey = nameof(WriteDataloadTaxRecordCsv);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteDataloadTaxRecordCsv(
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private Alert Write(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, string jurisdictionKey)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var currentDueDate = currentTaxCalculationDate.Date;
            var nextTaxCalculationDate = currentTaxCalculationDate.NextMonth;
            var nextDueDate = nextTaxCalculationDate.Date;
            var userCache = _mediator.CreateUserCache();
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            var holdCache = _mediator.GetHoldCache();

            var fields = new Dictionary<string, Func<EnterprisePropertyAccount, TaxRecord, CalculatedTaxRecordModel, CalculatedTaxRecordModel, string>>
            {
                { "JURISDICTION_CODE", (r, t, current, next) => r.JurisdictionKey },
                { "ACCOUNT_NUMBER", (r, t, current, next) => r.AccountNumber },
                { "ENTERPRISE_ID", (r, t, current, next) => "0" },
                { "PROPERTY_TYPE", (r, t, current, next) => PropertyAccountType.GetFor(r.PropertyType).Description },
                { "TAX_ROLL_ADDRESS_TYPE", (r, t, current, next) => InformationSource.TaxOffice.DatabaseKey },
                { "IS_CURRENT_TAX_ROLL_ADDRESS", (r, t, current, next) => "Y" },
                { "OWNER_NAME", (r, t, current, next) => r.OwnerName ?? "" },
                { "OWNER_STREET", (r, t, current, next) => r.OwnerAddress?.Street ?? "" },
                { "OWNER_CITY", (r, t, current, next) => r.OwnerAddress?.City ?? "" },
                { "OWNER_STATE", (r, t, current, next) => r.OwnerAddress?.State ?? "" },
                { "OWNER_ZIPCODE", (r, t, current, next) => r.OwnerAddress?.ZipCode ?? "" },
                { "OWNER_ZIPPLUS", (r, t, current, next) => r.OwnerAddress?.ZipPlus ?? "" },
                { "ADDRESS_ADD_DATE", (r, t, current, next) => r.OwnerAddress?.AddressAddDate.TryConvertUTCToLocalDateTime().DisplayAs_9_23_1976() },
                { "ADDRESS_RETURN_DATE", (r, t, current, next) => r.OwnerAddress?.ReturnDate is null ? "" : r.OwnerAddress.ReturnDate.TryConvertUTCToLocalDateTime().DisplayAs_9_23_1976() },
                { "ADDRESS_RETURN_TYPE", (r, t, current, next) => r.OwnerAddress?.ReturnDate is null ? "" : r.OwnerAddress.ReturnType },
                { "GEO_NUMBER", (r, t, current, next) => r.GeoNumber },
                { "LEGAL_DESCRIPTION", (r, t, current, next) => r.LegalDescription },
                { "FEE_3311_LETTER_SENT_FLAG", (r, t, current, next) => "" },
                { "LEGAL_INFO_SOURCE", (r, t, current, next) => r.LegalInfoSource },
                { "CAUSE_NUMBER", (r, t, current, next) => r.GetSuitCauseNumber() },
                { "BANKRUPTCY_CASE_NUMBER", (r, t, current, next) => r.GetBankruptcyCaseNumber() },
                { "HOLD_CONTESTED_CASE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "C") ? "Y" : "" },
                { "HOLD_CONTESTED_CASE_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "C") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "C")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_CONTESTED_CASE_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "C") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "C")?.Source ?? "" : "" },
                { "HOLD_OTHER", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "Y") ? "Y" : "" },
                { "HOLD_OTHER_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "Y") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "Y")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_OTHER_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "Y") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "Y")?.Source ?? "" : "" },
                { "HOLD_HARDSHIP", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "H") ? "Y" : "" },
                { "HOLD_HARDSHIP_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "H") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "H")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_HARDSHIP_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "H") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "H")?.Source ?? "" : "" },
                { "HOLD_PAYOUT_AGREEMENT", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "P") ? "Y" : "" },
                { "HOLD_PAYOUT_AGREEMENT_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "P") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "P")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_PAYOUT_AGREEMENT_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "P") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "P")?.Source ?? "" : "" },
                { "HOLD_AD_LITIGATION", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "A") ? "Y" : "" },
                { "HOLD_AD_LITIGATION_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "A") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "A")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_AD_LITIGATION_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "A") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "A")?.Source ?? "" : "" },
                { "HOLD_EXEMPT", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "E") ? "Y" : "" },
                { "HOLD_EXEMPT_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "E") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "E")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_EXEMPT_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "E") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "E")?.Source ?? "" : "" },
                { "HOLD_HOMESTEAD_PAYOUT", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "R") ? "Y" : "" },
                { "HOLD_HOMESTEAD_PAYOUT_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "R") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "R")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_HOMESTEAD_PAYOUT_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "R") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "R")?.Source ?? "" : "" },
                { "HOLD_OVER_65_DEFERRAL", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "O") ? "Y" : "" },
                { "HOLD_OVER_65_DEFERRAL_DATE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "O") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "O")?.Date.DisplayAs_9_23_1976() ?? "" : "" },
                { "HOLD_OVER_65_DEFERRAL_SOURCE", (r, t, current, next) => r.Holds.Count == 0 ? "" : r.Holds.Any(x => holdCache.Get(x.HoldKey).HoldCode == "O") ? r.Holds.FirstOrDefault(x => holdCache.Get(x.HoldKey).HoldCode == "O")?.Source ?? "" : "" },
                { "SITUS_ADDRESS_SOURCE", (r, t, current, next) => r.SitusAddressSource },
                { "SITUS_STREET", (r, t, current, next) => r.GetSitusAddress().Street ?? "" },
                { "SITUS_CITY", (r, t, current, next) => r.GetSitusAddress().City ?? "" },
                { "SITUS_STATE", (r, t, current, next) => r.GetSitusAddress().State ?? "" },
                { "SITUS_ZIPCODE", (r, t, current, next) => r.GetSitusAddress().ZipCode ?? "" },
                { "SITUS_ZIPPLUS", (r, t, current, next) => r.GetSitusAddress().ZipPlus ?? "" },
                { "ACRES", (r, t, current, next) => r.LegalInfo.Acres?.ToString() },
                { "TRACT", (r, t, current, next) => r.LegalInfo.Tract },
                { "BLOCK", (r, t, current, next) => r.LegalInfo.Block },
                { "LOT", (r, t, current, next) => r.LegalInfo.Lot },
                { "ADDITION", (r, t, current, next) => r.LegalInfo.Addition },
                { "MINERAL_INTEREST", (r, t, current, next) => r.LegalInfo.MineralInterest?.ToString() },
                { "TYPE_INTEREST", (r, t, current, next) => r.LegalInfo.TypeInterest },
                { "DECIMAL_INTEREST", (r, t, current, next) => r.LegalInfo.DecimalInterest?.ToString() },
                { "LEASE_TYPE", (r, t, current, next) => r.LegalInfo.LeaseType },
                { "MINERAL_LEASE_NUMBER", (r, t, current, next) => r.LegalInfo.MineralLeaseNumber?.ToString() },
                { "LAST_WORKSHEET", (r, t, current, next) => ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.GetLastWorksheetInfo(r.History, userCache) },
                { "DATA_LOAD_FILE_DATE", (r, t, current, next) => jurisdiction.DataLoadFileDate.DisplayAs_9_23_1976() },
                { "DATA_LOAD_FILE_NAME", (r, t, current, next) => jurisdiction.DataloadName },
                { "SUBJURISDICTION_CODE", (r, t, current, next) => t.SubjurisdictionKey },
                { "TAX_YEAR", (r, t, current, next) => t.TaxYear.ToString() },
                { "DELINQUENCY_DATE", (r, t, current, next) => t.DelinquencyDate.DisplayAs_9_23_1976() },
                { "BASE_TAX", (r, t, current, next) => t.BaseTax.ToString() },
                { "MAINTENANCE_OPERATIONS_TAX", (r, t, current, next) => t.MaintenanceOperationsTax.ToString() },
                { "INTEREST_SINKING_TAX", (r, t, current, next) => t.InterestSinkingTax.ToString() },
                { "CURRENT_DUE_DATE", (r, t, current, next) => currentDueDate.ToString("d") },
                { "CURRENT_PENALTY_DUE", (r, t, current, next) => current.PenaltyDue.ToString() },
                { "CURRENT_INTEREST_DUE", (r, t, current, next) => current.InterestDue.ToString() },
                { "CURRENT_FEE_SOURCE", (r, t, current, next) => current.FeeSource.MessageDescription },
                { "CURRENT_FEE_DUE", (r, t, current, next) => current.FeeDue.ToString() },
                { "CURRENT_TOTAL_DUE", (r, t, current, next) => current.TotalDue.ToString() },
                { "NEXT_DUE_DATE", (r, t, current, next) => nextDueDate.ToString("d") },
                { "NEXT_PENALTY_DUE", (r, t, current, next) => next.PenaltyDue.ToString() },
                { "NEXT_INTEREST_DUE", (r, t, current, next) => next.InterestDue.ToString() },
                { "NEXT_FEE_SOURCE", (r, t, current, next) => next.FeeSource.MessageDescription },
                { "NEXT_FEE_DUE", (r, t, current, next) => next.FeeDue.ToString() },
                { "NEXT_TOTAL_DUE", (r, t, current, next) => next.TotalDue.ToString() },
                { "CANCEL_INDICATOR", (r, t, current, next) => t.CancelIndicator },
                { "PAID_INDICATOR", (r, t, current, next) => t.PaidIndicator },
                { "ROLLBACK_INDICATOR", (r, t, current, next) => t.RollbackIndicator },
                { "TAX_RECORD_ENTERPRISE_ID", (r, t, current, next) => r.EnterprisePropertyAccountId }
            };

            var headingsInOrder = new[]
            {
                "JURISDICTION_CODE",
                "ACCOUNT_NUMBER",
                "ENTERPRISE_ID",
                "PROPERTY_TYPE",
                "TAX_ROLL_ADDRESS_TYPE",
                "IS_CURRENT_TAX_ROLL_ADDRESS",
                "OWNER_NAME",
                "OWNER_STREET",
                "OWNER_CITY",
                "OWNER_STATE",
                "OWNER_ZIPCODE",
                "OWNER_ZIPPLUS",
                "ADDRESS_ADD_DATE",
                "ADDRESS_RETURN_DATE",
                "ADDRESS_RETURN_TYPE",
                "GEO_NUMBER",
                "LEGAL_DESCRIPTION",
                "FEE_3311_LETTER_SENT_FLAG",
                "LEGAL_INFO_SOURCE",
                "CAUSE_NUMBER",
                "BANKRUPTCY_CASE_NUMBER",
                "HOLD_CONTESTED_CASE",
                "HOLD_CONTESTED_CASE_DATE",
                "HOLD_CONTESTED_CASE_SOURCE",
                "HOLD_OTHER",
                "HOLD_OTHER_DATE",
                "HOLD_OTHER_SOURCE",
                "HOLD_HARDSHIP",
                "HOLD_HARDSHIP_DATE",
                "HOLD_HARDSHIP_SOURCE",
                "HOLD_PAYOUT_AGREEMENT",
                "HOLD_PAYOUT_AGREEMENT_DATE",
                "HOLD_PAYOUT_AGREEMENT_SOURCE",
                "HOLD_AD_LITIGATION",
                "HOLD_AD_LITIGATION_DATE",
                "HOLD_AD_LITIGATION_SOURCE",
                "HOLD_EXEMPT",
                "HOLD_EXEMPT_DATE",
                "HOLD_EXEMPT_SOURCE",
                "HOLD_HOMESTEAD_PAYOUT",
                "HOLD_HOMESTEAD_PAYOUT_DATE",
                "HOLD_HOMESTEAD_PAYOUT_SOURCE",
                "HOLD_OVER_65_DEFERRAL",
                "HOLD_OVER_65_DEFERRAL_DATE",
                "HOLD_OVER_65_DEFERRAL_SOURCE",
                "SITUS_ADDRESS_SOURCE",
                "SITUS_STREET",
                "SITUS_CITY",
                "SITUS_STATE",
                "SITUS_ZIPCODE",
                "SITUS_ZIPPLUS",
                "ACRES",
                "TRACT",
                "BLOCK",
                "LOT",
                "ADDITION",
                "MINERAL_INTEREST",
                "TYPE_INTEREST",
                "DECIMAL_INTEREST",
                "LEASE_TYPE",
                "MINERAL_LEASE_NUMBER",
                "LAST_WORKSHEET",
                "DATA_LOAD_FILE_DATE",
                "DATA_LOAD_FILE_NAME",
                "SUBJURISDICTION_CODE",
                "TAX_YEAR",
                "DELINQUENCY_DATE",
                "BASE_TAX",
                "MAINTENANCE_OPERATIONS_TAX",
                "INTEREST_SINKING_TAX",
                "CURRENT_DUE_DATE",
                "CURRENT_PENALTY_DUE",
                "CURRENT_INTEREST_DUE",
                "CURRENT_FEE_SOURCE",
                "CURRENT_FEE_DUE",
                "CURRENT_TOTAL_DUE",
                "NEXT_DUE_DATE",
                "NEXT_PENALTY_DUE",
                "NEXT_INTEREST_DUE",
                "NEXT_FEE_SOURCE",
                "NEXT_FEE_DUE",
                "NEXT_TOTAL_DUE",
                "CANCEL_INDICATOR",
                "PAID_INDICATOR",
                "ROLLBACK_INDICATOR",
                "TAX_RECORD_ENTERPRISE_ID"
            };

            var tempFileName = _mediator.Send(new GetTempFileName.Request()).Result;
            var tempFilePath = tempFileName + "_" + jurisdictionKey + ".csv";

            try
            {
                var taxRecords = enterprisePropertyAccounts
                    .SelectMany(x => x.TaxRecords.Select(y => new
                    {
                        Account = x,
                        TaxRecord = y
                    }))
                    .OrderBy(x => x.Account.AccountNumber)
                    .ThenBy(x => x.TaxRecord.SubjurisdictionKey)
                    .ThenBy(x => x.TaxRecord.TaxYear)
                    .Memoize(1);
                using (var writer = _fileSystemService.CreateTextFile(tempFilePath))
                {
                    writer.WriteLine("\"" + string.Join("\",\"", headingsInOrder) + "\"");
                    foreach (var record in taxRecords)
                    {
                        var judgmentDate = record.Account.GetJudgmentDate();
                        var subjurisdiction = subjurisdictionCache.TryGet(record.TaxRecord.SubjurisdictionKey);
                        if (subjurisdiction is null)
                        {
                            var message = "subjurisdiction code '" + record.TaxRecord.SubjurisdictionKey + "' is invalid on account " + record.Account.AccountNumber;
                            return Alert.Failure(message);
                        }

                        var propertyType = PropertyAccountType.GetFor(record.Account.PropertyType);
                        var currentDue = _mediator.Send(new CalculateTaxes.Request(record.TaxRecord, true, currentTaxCalculationDate, judgmentDate, subjurisdiction, propertyType)).Result;
                        var nextDue = _mediator.Send(new CalculateTaxes.Request(record.TaxRecord, true, nextTaxCalculationDate, judgmentDate, subjurisdiction, propertyType)).Result;
                        var csvLine = "\"" + headingsInOrder.Select(x => fields[x](record.Account, record.TaxRecord, currentDue, nextDue).ToNonNull().Replace("\"", "\"\"")).Join("\",\"") + "\"";
                        writer.WriteLine(csvLine);
                    }
                }
            }
            catch (Exception e)
            {
                aeridyAndDevLogger.Error("Error exporting taxes from substantial list " + jurisdictionKey + " -- " + e.Message, e);

                return Alert.Failure(" failed creating csv load file -- " + e.Message, 500);
            }

            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Csv.MimeType, jurisdictionKey + " Tax Record Export " + currentTaxCalculationDate.Date.ToString("s") + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Substantial List Tax Record Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Write(request.EnterprisePropertyAccounts, request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, string jurisdictionKey)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                JurisdictionKey = jurisdictionKey;
            }

            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public string JurisdictionKey { get; }
        }
    }
}