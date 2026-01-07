using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class WriteTaxRecordsInMapoutFormatCsv : RequestHandler<WriteTaxRecordsInMapoutFormatCsv.Request, Alert>
    {
        public const string SessionKey = nameof(WriteTaxRecordsInMapoutFormatCsv);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WriteTaxRecordsInMapoutFormatCsv(
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        private Alert WriteCsv(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, string jurisdictionKey)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
            var holdCache = _mediator.GetHoldCache();

            var fields = new Dictionary<string, Func<EnterprisePropertyAccount, TaxRecord, string>>
            {
                { "ID", (a, t) => a.EnterprisePropertyAccountId + "+" + t.Key },
                { "Tax_Roll_Key", (a, t) => "" },
                { "Jurisdiction_LNumber", (a, t) => jurisdictionKey },
                { "Type_Tax", (a, t) => PropertyAccountType.GetFor(a.PropertyType).DataloadFileCode },
                { "Account_Number", (a, t) => a.AccountNumber },
                { "Geo_Number", (a, t) => a.GeoNumber },
                { "Subjurisdiction_Code", (a, t) => subjurisdictionCache.TryGet(t.SubjurisdictionKey)?.SubjurisdictionCode ?? "" },
                { "Tax_Year", (a, t) => t.TaxYear.ToString() },
                { "Name_1", (a, t) => a.TaxRollOwner.Name },
                { "Name_2", (a, t) => a.TaxRollOwner.Address?.CareOf },
                { "Mailing_Address_1", (a, t) => a.TaxRollOwner.Address?.Street },
                { "Mailing_Address_2", (a, t) => "" },
                { "Mailing_Address_City", (a, t) => a.TaxRollOwner.Address?.City },
                { "Mailing_Address_State", (a, t) => a.TaxRollOwner.Address?.State },
                { "Mailing_Address_Zipcode", (a, t) => a.TaxRollOwner.Address?.ZipCode },
                { "Mailing_Address_Zipplus", (a, t) => a.TaxRollOwner.Address?.ZipPlus },
                { "Return_Indicator", (a, t) => !(a.ReturnDate is null) ? "Y" : "" },
                { "Legal_Property_Description", (a, t) => a.LegalDescription },
                { "Hold_Indicator", (a, t) => a.Holds.Select(x => x.HoldKey).Select(x => holdCache.Get(x).HoldCode).Join("") },
                { "Situs_Address_1", (a, t) => a.ClientSitusAddress?.Street },
                { "Situs_Address_2", (a, t) => "" },
                { "Situs_Address_City", (a, t) => a.ClientSitusAddress?.City },
                { "Situs_Address_State", (a, t) => a.ClientSitusAddress?.State },
                { "Situs_Address_Zipcode", (a, t) => a.ClientSitusAddress?.ZipCode },
                { "Situs_Address_Zipplus", (a, t) => a.ClientSitusAddress?.ZipPlus },
                { "Original_Tax", (a, t) => "" },
                { "M_O_Tax", (a, t) => t.MaintenanceOperationsTax > 0 ? t.MaintenanceOperationsTax.ToString() : "" },
                { "I_S_Tax", (a, t) => t.InterestSinkingTax > 0 ? t.InterestSinkingTax.ToString() : "" },
                { "Base_Tax", (a, t) => t.BaseTax.ToString() },
                { "Comment", (a, t) => "" },
                { "Sue_Indicator", (a, t) => "" },
                { "Cancel_Indicator", (a, t) => CancelIndicatorType.GetFor(t.CancelIndicator) == CancelIndicatorType.No ? "" : CancelIndicatorType.GetFor(t.CancelIndicator).DataloadFileCode },
                { "Paid_Indicator", (a, t) => PaidIndicatorType.GetFor(t.PaidIndicator) == PaidIndicatorType.No ? "" : PaidIndicatorType.GetFor(t.PaidIndicator).DataloadFileCode },
                { "Cause", (a, t) => a.ClientSuitCauseNumber },
                { "Bankruptcy", (a, t) => a.ClientBankruptcyCaseNumber },
                { "Juris_Cause", (a, t) => "" },
                { "Rollback_Sup_Indicator", (a, t) => t.RollbackIndicator != "N" ? t.RollbackIndicator : "" },
                { "Rollback_Sup_Date", (a, t) => t.RollbackIndicator != "N" ? t.DelinquencyDate?.Date.ToString("yyyyMMdd") : "" },
                { "Judgment_Date", (a, t) => "" },
                { "Last_Person_to_Update", (a, t) => "" },
                { "Last_Update", (a, t) => jurisdiction.DataLoadFileDate?.Date.ToString("d") },
                { "Acres", (a, t) => a.LegalInfo?.Acres.ToString() },
                { "Tract", (a, t) => a.LegalInfo?.Tract },
                { "Block", (a, t) => a.LegalInfo?.Block },
                { "Lot", (a, t) => a.LegalInfo?.Lot },
                { "Addition", (a, t) => a.LegalInfo?.Addition },
                { "Mineral_Interest", (a, t) => a.LegalInfo?.MineralInterest.ToString() },
                { "Type_Interest", (a, t) => a.LegalInfo?.TypeInterest },
                { "Decimal_Interest", (a, t) => a.LegalInfo?.DecimalInterest.ToString() },
                { "Lease_Type", (a, t) => a.LegalInfo?.LeaseType },
                { "Mineral_Lease_Number", (a, t) => a.LegalInfo?.MineralLeaseNumber?.ToString() },
                { "Receipt", (a, t) => "" },
                { "Judgment_From_Yr", (a, t) => "" },
                { "Judgment_To_Yr", (a, t) => "" },
                { "Payout_YY", (a, t) => "" },
                { "Payout_MM", (a, t) => "" },
                { "Payout_DD", (a, t) => "" },
                { "Law_3311_Flag", (a, t) => "" },
            };

            var headingsInOrder = new[]
            {
                "ID",
                "Tax_Roll_Key",
                "Jurisdiction_LNumber",
                "Type_Tax",
                "Account_Number",
                "Geo_Number",
                "Subjurisdiction_Code",
                "Tax_Year",
                "Name_1",
                "Name_2",
                "Mailing_Address_1",
                "Mailing_Address_2",
                "Mailing_Address_City",
                "Mailing_Address_State",
                "Mailing_Address_Zipcode",
                "Mailing_Address_Zipplus",
                "Return_Indicator",
                "Legal_Property_Description",
                "Hold_Indicator",
                "Situs_Address_1",
                "Situs_Address_2",
                "Situs_Address_City",
                "Situs_Address_State",
                "Situs_Address_Zipcode",
                "Situs_Address_Zipplus",
                "Original_Tax",
                "M_O_Tax",
                "I_S_Tax",
                "Base_Tax",
                "Comment",
                "Sue_Indicator",
                "Cancel_Indicator",
                "Paid_Indicator",
                "Cause",
                "Bankruptcy",
                "Juris_Cause",
                "Rollback_Sup_Indicator",
                "Rollback_Sup_Date",
                "Judgment_Date",
                "Last_Person_to_Update",
                "Last_Update",
                "Acres",
                "Tract",
                "Block",
                "Lot",
                "Addition",
                "Mineral_Interest",
                "Type_Interest",
                "Decimal_Interest",
                "Lease_Type",
                "Mineral_Lease_Number",
                "Receipt",
                "Judgment_From_Yr",
                "Judgment_To_Yr",
                "Payout_YY",
                "Payout_MM",
                "Payout_DD",
                "Law_3311_Flag",
            };

            var tempFileName = _mediator.Send(new GetTempFileName.Request()).Result;
            var tempFilePath = tempFileName + "_" + jurisdictionKey + ".txt";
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
//					writer.WriteLine("\"" + string.Join("\",\"", headingsInOrder) + "\"");
                    foreach (var record in taxRecords)
                    {
                        var subjurisdiction = subjurisdictionCache.TryGet(record.TaxRecord.SubjurisdictionKey);
                        if (subjurisdiction is null)
                        {
                            continue;
//							;
//							var message = "subjurisdiction code '" + record.TaxRecord.SubjurisdictionKey + "' is invalid on account " + record.Account.AccountNumber;
//							return Alert.Failure(message);
                        }

                        var csvLine = "\"" + headingsInOrder.Select(x => fields[x](record.Account, record.TaxRecord).ToNonNull().Replace("\"", "\"\"")).Join("\",\"") + "\"";
                        writer.WriteLine(csvLine);
                    }
                }
            }
            catch (Exception e)
            {
                aeridyAndDevLogger.Error("Error exporting taxes from substantial list " + jurisdictionKey + " -- " + e.Message, e);

                return Alert.Failure(" failed creating csv load file -- " + e.Message, 500);
            }

            var fileDownloadInfo = new FileDownloadInfo(tempFilePath, ReportOutputType.Csv.MimeType, jurisdictionKey + " Tax Record Export In Mapout Format " + currentDateTime.ToString("s") + ".csv");
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Substantial List Tax Record Export In Mapout Format")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return WriteCsv(request.EnterprisePropertyAccounts, request.JurisdictionKey);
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