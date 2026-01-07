using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadTaxRecordsFromMapoutFile : RequestHandler<GetDataloadTaxRecordsFromMapoutFile.Request, IEnumerable<DataloadAccountTaxRecord>>
    {
        public const int MaxMailingStreetLength = 130;
        public const int MaxName1Length = 50;
        public const int MaxName2Length = 50;
        public const int YearPropertyTaxIntroducedInTexas = SuitSystem.Core.Constants.Years.MinDateYear;
        public const string TwoOwnersHaveTheSameAccountNumberMessage = "Two owners have the same account number:";
        public const string TwoOwnersVs = " -- vs -- ";
        public const string EightZeroesRollbackDate = "00000000";

        public static IEnumerable<DataloadAccountTaxRecord> Convert(IEnumerable<MapoutFileRecord> accounts, string sourceFile)
{
    var accountNumberToOwnerLookup = new Dictionary<string, string>();
    var accountNumberToGeoNumber = new Dictionary<string, string>();
    var accountNumberSubjurisdictionTaxYearToPaidIndicator = new Dictionary<string, string>();
    var accountNumberSubjurisdictionTaxYearToCancelIndicator = new Dictionary<string, string>();
    var accountNumberSubjurisdictionTaxYearToDelinquencyDate = new Dictionary<string, string>();
    var accountNumberSubjurisdictionTaxYearToRollbackIndicator = new Dictionary<string, string>();

    var recordNum = 0;
    var ownerKeyToPipId = new Dictionary<string, int>();
    string previousOwnerKey = null;
    var pipId = 0;
    var currentYear = DateTime.Now.Year;

    foreach (var account in accounts)
    {
        if (string.IsNullOrEmpty(account.Id))
        {
            account.Id = recordNum.ToString();
        }

        var dataloadAccount = Convert(account, currentYear, sourceFile);
        
        // Use the new properties directly from the source record for efficiency
        var ownerKey = GetOwnerKey(
            dataloadAccount.Name1,
            dataloadAccount.Name2,
            dataloadAccount.MailingStreet,
            dataloadAccount.MailingCity,
            dataloadAccount.MailingState,
            dataloadAccount.MailingZipCode);

        if (ownerKey != previousOwnerKey)
        {
            if (!ownerKeyToPipId.TryGetValue(ownerKey, out pipId))
            {
                pipId = recordNum + 1;
                ownerKeyToPipId.Add(ownerKey, ++recordNum);
            }
            previousOwnerKey = ownerKey;
        }

        dataloadAccount.DataloadPipId = pipId;
        
        // Use the new normalized properties here
        var taxRecordKey = GetTaxRecordKey(dataloadAccount);
        var normalizedAccountNumber = account.NormalizedAccountNumber;
        var normalizedTaxYear = account.NormalizedTaxYear;
        
        // Update CheckForMultipleOwners to use the new property
        CheckForMultipleOwners(accountNumberToOwnerLookup, normalizedAccountNumber, dataloadAccount.ErrorMessages, account.AccountNumber, ownerKey);

        // Update CheckAndAddDuplicate calls to use the new properties
        CheckAndAddDuplicate(accountNumberToGeoNumber, normalizedAccountNumber, account.NormalizedGeoNumber, "Account has multiple geo numbers: {1} vs {2} kept {1}", dataloadAccount, account, NotificationSeverity.Info);
        CheckAndAddDuplicate(accountNumberSubjurisdictionTaxYearToPaidIndicator, taxRecordKey, account.PaidIndicator, "Tax record for {0} appears twice in the file with different paid indicators: {1} vs {2}", dataloadAccount, account, NotificationSeverity.Error);
        CheckAndAddDuplicate(accountNumberSubjurisdictionTaxYearToCancelIndicator, taxRecordKey, account.CancelIndicator, "Tax record for {0} appears twice with different cancel indicators: {1} vs {2}", dataloadAccount, account, NotificationSeverity.Error);
        CheckAndAddDuplicate(accountNumberSubjurisdictionTaxYearToDelinquencyDate, taxRecordKey, account.RollbackSupDate, "Tax record for {0} appears twice with different delinquency dates: {1} vs {2}", dataloadAccount, account, NotificationSeverity.Warning);
        CheckAndAddDuplicate(accountNumberSubjurisdictionTaxYearToRollbackIndicator, taxRecordKey, account.RollbackSupIndicator, "Tax record for {0} appears twice with different rollback indicators: {1} vs {2}", dataloadAccount, account, NotificationSeverity.Warning);

        CheckForInvalidTaxYear(normalizedTaxYear, dataloadAccount, account, currentYear);

        yield return dataloadAccount;
    }
}        
        /// <summary>
        /// Creates a composite key for tax record lookups.
        /// </summary>
        private static string GetTaxRecordKey(DataloadAccountTaxRecord dataloadAccount)
        {
            return $"{dataloadAccount.AccountNumber} {dataloadAccount.SubjurisdictionCode ?? ""} {dataloadAccount.TaxYear ?? ""}";
        }

        public static string GetOwnerKey(
            [CanBeNull] string dataloadAccountName1,
            [CanBeNull] string dataloadAccountName2,
            [CanBeNull] string dataloadAccountMailingStreet,
            [CanBeNull] string dataloadAccountMailingCity,
            [CanBeNull] string dataloadAccountMailingState,
            [CanBeNull] string dataloadAccountMailingZipCode)
        {
            var builder = new StringBuilder();
            builder.AppendLine(dataloadAccountName1?.ToUpperInvariant() ?? "");
            builder.AppendLine(dataloadAccountName2?.ToUpperInvariant() ?? "");
            builder.AppendLine(dataloadAccountMailingStreet?.ToUpperInvariant() ?? "");
            builder.AppendLine(dataloadAccountMailingCity?.ToUpperInvariant() ?? "");
            builder.AppendLine(dataloadAccountMailingState?.ToUpperInvariant() ?? "");
            builder.AppendLine(dataloadAccountMailingZipCode?.ToUpperInvariant() ?? "");
            return builder.ToString();
        }

        private static void CheckForInvalidTaxYear(string taxRecordKey,
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord csvAccount,
            int currentYear)
        {
            if (!int.TryParse(dataloadAccountTaxRecord.TaxYear, out var year) || year < YearPropertyTaxIntroducedInTexas || year >= currentYear)
            {
                dataloadAccountTaxRecord.ErrorMessages.Add(new DataloadErrorMessage
                {
                    AccountNumber = csvAccount.AccountNumber, // use unmodified value
                    Description = "Tax record for " + taxRecordKey + " has an invalid tax year: " + (dataloadAccountTaxRecord.TaxYear ?? "(Blank)"),
                    Severity = nameof(NotificationSeverity.Error)
                });
            }
        }

        private static void CheckAndAddDuplicate(
            IDictionary<string, string> dictionary,
            string key,
            string value,
            string descriptionTemplate,
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord csvAccount,
            NotificationSeverity severity)
        {
            var actual = value.EmptyToNull(true) ?? "";
            if (!dictionary.TryGetValue(key, out var storedValue))
            {
                dictionary.Add(key, actual);
            }
            else
            {
                var expected = storedValue.EmptyToNull(true) ?? "";
                if (expected != actual)
                {
                    dataloadAccountTaxRecord.ErrorMessages.Add(new DataloadErrorMessage
                    {
                        AccountNumber = csvAccount.AccountNumber,
                        Description = string.Format(descriptionTemplate, key, expected.EmptyToNull(true) ?? "(Blank)", actual.EmptyToNull(true) ?? "(Blank)"),
                        Severity = nameof(severity)
                    });
                }
            }
        }

        public static void CheckForMultipleOwners(IDictionary<string, string> accountNumberToOwnerLookup,
            string upperAccountNumber,
            IList<DataloadErrorMessage> notification,
            string clientAccountNumber,
            string ownerKey)
        {
            if (!accountNumberToOwnerLookup.TryGetValue(upperAccountNumber, out var owner))
            {
                accountNumberToOwnerLookup.Add(upperAccountNumber, ownerKey);
            }
            else if (owner != ownerKey)
            {
                notification.Add(new DataloadErrorMessage
                {
                    AccountNumber = clientAccountNumber, // use unmodified value
                    Description = TwoOwnersHaveTheSameAccountNumberMessage + owner + TwoOwnersVs + ownerKey,
                    Severity = nameof(NotificationSeverity.Error)
                });
            }
        }

        public static DataloadAccountTaxRecord Convert(MapoutFileRecord intermediateFileAccount, string sourceFile = null)
        {
            return Convert(intermediateFileAccount, DateTime.Now.Year, sourceFile);
        }

        private static DataloadAccountTaxRecord Convert(MapoutFileRecord intermediateFileAccount,
            int currentYear,
            string sourceFile = null)
        {
            var dataloadAccount = new DataloadAccountTaxRecord { SourceFile = Path.GetFileName(sourceFile) };
            PopulateId(dataloadAccount, intermediateFileAccount);
            PopulateFileDate(dataloadAccount, intermediateFileAccount);
            PopulateTaxRollKey(dataloadAccount, intermediateFileAccount);
            PopulateJurisdictionCode(dataloadAccount, intermediateFileAccount); // must come before PopulateAccountNumberGeoNumberAndMvbaAccountNumber()
            PopulateSubjurisdictionCode(dataloadAccount, intermediateFileAccount);
            PopulateAccountNumberGeoNumberAndMvbaAccountNumber(dataloadAccount, intermediateFileAccount); // must come before PopulateName()
            PopulateName(dataloadAccount, intermediateFileAccount);
            PopulateMailingAddress(dataloadAccount, intermediateFileAccount);
            PopulateReturnIndicator(dataloadAccount, intermediateFileAccount);
            PopulatePropertyType(dataloadAccount, intermediateFileAccount);
            PopulateLegalDescription(dataloadAccount, intermediateFileAccount);
            PopulateSelectFlag(dataloadAccount, intermediateFileAccount);
            PopulateCauseNumber(dataloadAccount, intermediateFileAccount);
            PopulateJurisCauseNumber(dataloadAccount, intermediateFileAccount);
            PopulateJudgmentDate(dataloadAccount, intermediateFileAccount, currentYear);
            PopulateSitusAddress(dataloadAccount, intermediateFileAccount);
            PopulateLegalInfo(dataloadAccount, intermediateFileAccount);
            PopulateReceipt(dataloadAccount, intermediateFileAccount);
            PopulatePropertyLoadCommentAndBankruptcy(dataloadAccount, intermediateFileAccount);
            PopulateHoldIndicator(dataloadAccount, intermediateFileAccount);
            PopulateTaxYear(dataloadAccount, intermediateFileAccount, currentYear);
            PopulateDelinquencyDate(dataloadAccount, intermediateFileAccount, currentYear);
            PopulateOriginalTax(dataloadAccount, intermediateFileAccount);
            PopulateBaseTax(dataloadAccount, intermediateFileAccount);
            PopulateMaintenanceOperationsTax(dataloadAccount, intermediateFileAccount);
            PopulateInterestSinkingTax(dataloadAccount, intermediateFileAccount);
            PopulateCancelIndicator(dataloadAccount, intermediateFileAccount);
            PopulatePaidIndicator(dataloadAccount, intermediateFileAccount);
            PopulateRollbackIndicator(dataloadAccount, intermediateFileAccount);
            PopulateJudgmentFromYear(dataloadAccount, intermediateFileAccount, currentYear);
            PopulateJudgmentToYear(dataloadAccount, intermediateFileAccount, currentYear);
            PopulatePayoutDate(dataloadAccount, intermediateFileAccount, currentYear);
            return dataloadAccount;
        }

        private static void PopulateFileDate([NotNull] DataloadAccountTaxRecord dataloadAccount, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccount.FileDate = intermediateFileAccount.FileDate;
        }

        [CanBeNull]
        private static DateTime? ParseDateIfValid(string value, int yearStart, int monthStart, int dayStart)
        {
            if (!int.TryParse(value.Substring(yearStart, 4), out var year) || year < YearPropertyTaxIntroducedInTexas)
            {
                return null;
            }

            if (!int.TryParse(value.Substring(monthStart, 2), out var month) || month < 1 || month > 12)
            {
                return null;
            }

            if (!int.TryParse(value.Substring(dayStart, 2), out var day) || day < 1 || day > 31)
            {
                return null;
            }

            if (DateTime.DaysInMonth(year, month) >= day)
            {
                return new DateTime(year, month, day);
            }

            return null;
        }

        public static DateTime? ParseDateIfValid_MM_SLASH_dd_SLASH_yyyy(string value)
        {
            DateTime? result;
            if (string.IsNullOrEmpty(value) || value.Length != 10 || value[2] != '/' || value[5] != '/')
            {
                result = null;
            }
            else
            {
                result = ParseDateIfValid(value, 6, 0, 3);
            }

            return result;
        }

        private static string GetRecordIdentifier(MapoutFileRecord record)
        {
            if (!string.IsNullOrEmpty(record.AccountNumber))
            {
                var identifier = $"Account: {record.AccountNumber.Trim()}";
                if (!string.IsNullOrEmpty(record.GeoNumber))
                {
                    identifier += $", Geo: {record.GeoNumber.Trim()}";
                }
                return identifier;
            }
            return $"Tax Roll Key: {record.TaxRollKey}";
        }

        private static void LogMessage(NotificationSeverity severity,
            MapoutFileRecord intermediateFileAccount,
            string message,
            DataloadAccountTaxRecord dataloadAccountTaxRecord)
        {
            var identifier = GetRecordIdentifier(intermediateFileAccount);
            dataloadAccountTaxRecord.ErrorMessages.Add(new DataloadErrorMessage
            {
                AccountNumber = intermediateFileAccount.AccountNumber,
                Severity = severity.ToString(),
                Description = $"{identifier} -- {message}"
            });
        }

        private static void PopulateAccountNumberGeoNumberAndMvbaAccountNumber([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var accountNumber = !(intermediateFileAccount.AccountNumber is null) ? FilterAccountNumberCharacters(intermediateFileAccount.AccountNumber, dataloadAccountTaxRecord.JurisdictionCode) : "";
            var geoNumber = !(intermediateFileAccount.GeoNumber is null) ? CollectAlphaNumerics(intermediateFileAccount.GeoNumber) : "";
            dataloadAccountTaxRecord.GeoNumber = geoNumber;
            dataloadAccountTaxRecord.MvbaAccountNumber = accountNumber + geoNumber;

            if (accountNumber.Length > 0)
            {
                dataloadAccountTaxRecord.AccountNumber = accountNumber;
            }
            else if (geoNumber.Length == 0)
            {
                LogMessage(NotificationSeverity.Info,
                    intermediateFileAccount,
                    "No Account or GeoNumber Id = " + intermediateFileAccount.Id,
                    dataloadAccountTaxRecord);
                var temp = "UNKNOWN " + intermediateFileAccount.Id;
                dataloadAccountTaxRecord.MvbaAccountNumber = temp;
                dataloadAccountTaxRecord.AccountNumber = temp;
            }
            else
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                dataloadAccountTaxRecord.AccountNumber = null;
            }
        }

        // ReSharper disable once UnusedParameter.Global
        public static string FilterAccountNumberCharacters(string input, string jurisdictionKey)
        {
            // if (jurisdictionKey == "L195AD") // Reeves CAD
            // {
            //     return CollectAlphaNumericsAndCertainPunctuation(input);
            // }

            return CollectAlphaNumerics(input);
        }

        public static string CollectAlphaNumerics(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var sb = new StringBuilder(input.Length);
            foreach (var ch in input)
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9'))
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }
        
        public static string CollectAlphaNumericsAndCertainPunctuation(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }


            // don't use char.IsLetterOrDigit because that allows unicode letters and digits
            var sb = new StringBuilder(input.Length);
            foreach (var ch in input)
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9')
                    || ch == '-' || ch == '.') // L195AD uses: - and .
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        private static void PopulateAcres([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            decimal? value = null;
            if (!(intermediateFileAccount.LegalInfo is null))
            {
                value = intermediateFileAccount.LegalInfo.Acres;
            }

            if (value == 0)
            {
                value = null;
            }

            dataloadAccountTaxRecord.Acres = value;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.Acres.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.Acres.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateAddition([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.Addition = !(intermediateFileAccount.LegalInfo?.Addition is null) ? intermediateFileAccount.LegalInfo.Addition.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Addition, "Addition", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateBaseTax([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.BaseTax = intermediateFileAccount.BaseTax;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.BaseTax.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.BaseTax.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateBlock([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.Block = !(intermediateFileAccount.LegalInfo?.Block is null) ? intermediateFileAccount.LegalInfo.Block.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Block, "Block", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateCancelIndicator([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.CancelIndicator is null) ? intermediateFileAccount.CancelIndicator.Trim() : "";
            if (value != "Y" && value != "I")
            {
                value = "N";
            }

            dataloadAccountTaxRecord.CancelIndicator = value;
        }

        private static void PopulateCauseNumber([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.CauseNumber = !(intermediateFileAccount.Cause is null) ? intermediateFileAccount.Cause.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.CauseNumber, "CauseNumber", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateDecimalInterest([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.DecimalInterest = intermediateFileAccount.LegalInfo?.DecimalInterest;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.DecimalInterest.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.DecimalInterest.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateDelinquencyDate(
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var rollbackSupDate = intermediateFileAccount.RollbackSupDate?.Trim();

            // Now handle valid date strings from the file
            if (!string.IsNullOrEmpty(rollbackSupDate))
            {
                // handle "00000000" (8 zeroes) and "0000000" (7 zeroes historical bug)
                if (rollbackSupDate.All(x => x == '0'))
                {
                    dataloadAccountTaxRecord.DelinquencyDate = null;
                    return;
                }
                
                var parseResult = TryParseDateWithValidation(rollbackSupDate, "yyyyMMdd", currentYear);
                if (parseResult.Status == DateParseStatus.Success)
                {
                    // ReSharper disable once PossibleInvalidOperationException
                    dataloadAccountTaxRecord.DelinquencyDate = parseResult.Date.Value.ToString("MM/dd/yyyy");
                }
                else
                {
                    LogMessage(MapParseStatusToSeverity(parseResult.Status),
                        intermediateFileAccount,
                        $"Delinquency Date '{rollbackSupDate}' is invalid - {parseResult.Status}",
                        dataloadAccountTaxRecord);
                }
                return;
            }

            // Fallback logic for when rollbackSupDate is null or empty
            if (dataloadAccountTaxRecord.TaxYearAsInt.HasValue)
            {
                var delinquencyDate = DateTimeExtensions.GetDelinquencyDate(dataloadAccountTaxRecord.TaxYearAsInt.Value);
                dataloadAccountTaxRecord.DelinquencyDate = delinquencyDate.ToString("MM/dd/yyyy");
            }
            else
            {
                dataloadAccountTaxRecord.DelinquencyDate = null;
            }
        }
        private static NotificationSeverity MapParseStatusToSeverity(DateParseStatus status)
        {
            switch (status)
            {
                case DateParseStatus.DateTooFarInFuture:
                    return NotificationSeverity.Warning;
                case DateParseStatus.DateTooOld:
                case DateParseStatus.InvalidFormat:
                    return NotificationSeverity.Error;
                default:
                    return NotificationSeverity.Info; // Or a more suitable default
            }
        }
        
        private enum DateParseStatus
        {
            Success,
            DateTooFarInFuture,
            DateTooOld,
            InvalidFormat
        }

        private class DateParseResult
        {
            public DateTime? Date { get; set; }
            public DateParseStatus Status { get; set; }
        }

        /// <summary>
        /// Tries to parse and validate a date string based on a provided format.
        /// </summary>
        private static DateParseResult TryParseDateWithValidation(string value, string format, int currentYear)
        {
            if (string.IsNullOrEmpty(value) || !DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                return new DateParseResult { Status = DateParseStatus.InvalidFormat };
            }

            if (parsedDate.Year < YearPropertyTaxIntroducedInTexas)
            {
                return new DateParseResult { Status = DateParseStatus.DateTooOld };
            }

            // A more lenient check for future dates is often needed for data validation
            if (parsedDate.Year > currentYear + 5)
            {
                return new DateParseResult { Status = DateParseStatus.DateTooFarInFuture };
            }

            return new DateParseResult { Date = parsedDate, Status = DateParseStatus.Success };
        }
        
        private static void PopulateHoldIndicator([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.HoldIndicator is null) ? intermediateFileAccount.HoldIndicator.Trim() : "";
            switch (value)
            {
                case "":
                case "Q":
                case "D":
                case "S":
                    value = null;
                    break;
                case "R":
                case "A":
                case "E":
                case "H":
                case "O":
                case "P":
                case "Y":
                    break;
                default:
                    value = "Y";
                    break;
            }

            dataloadAccountTaxRecord.HoldIndicator = value;
        }

        private static void PopulateId([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.Id is null) ? intermediateFileAccount.Id.Trim() : "";
            if (value.Length == 0)
            {
                LogMessage(NotificationSeverity.Error, intermediateFileAccount, "Does not have an ID", dataloadAccountTaxRecord);
            }

            dataloadAccountTaxRecord.FileLineId = value;
        }

        private static void PopulateInterestSinkingTax([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.InterestSinkingTax = intermediateFileAccount.InterestSinkingTax;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.InterestSinkingTax.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.InterestSinkingTax.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }
        
        private static void PopulateJudgmentDate(
            [NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var value = intermediateFileAccount.JudgmentDate?.Trim();
            DateTime? judgmentDate = null;

            if (!string.IsNullOrEmpty(value))
            {
                // handle "00000000" (8 zeroes) and "0000000" (7 zeroes historical bug)
                if (value.All(x=>x == '0'))
                {
                    // judgmentDate = null;
                }
                else
                {
                    var parseResult = TryParseJudgmentDate(value, currentYear);

                    switch (parseResult.Status)
                    {
                        case DateParseStatus.Success:
                            judgmentDate = parseResult.Date;
                            break;
                        case DateParseStatus.DateTooFarInFuture:
                            LogMessage(NotificationSeverity.Warning,
                                intermediateFileAccount,
                                $"Judgment Date '{value}' is invalid - year is in the future.",
                                dataloadAccountTaxRecord);
                            return;
                        case DateParseStatus.DateTooOld:
                            LogMessage(NotificationSeverity.Error,
                                intermediateFileAccount,
                                $"Judgment Date '{value}' is invalid - year is before property tax was introduced.",
                                dataloadAccountTaxRecord);
                            return;
                        case DateParseStatus.InvalidFormat:
                            LogMessage(NotificationSeverity.Error,
                                intermediateFileAccount,
                                $"Judgment Date '{value}' is invalid.",
                                dataloadAccountTaxRecord);
                            return;
                    }
                }
            }

            dataloadAccountTaxRecord.JudgmentDate = judgmentDate?.ToString("MM/dd/yyyy");
        }
        
        /// <summary>
        /// Tries to parse and validate a judgment date string in either YYYYMMDD or MM/dd/yyyy format.
        /// </summary>
        private static DateParseResult TryParseJudgmentDate(string value, int currentYear)
        {
            // Try parsing YYYYMMDD format first
            if (DateTime.TryParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                // Now apply validation rules
                if (parsedDate.Year < YearPropertyTaxIntroducedInTexas)
                {
                    return new DateParseResult { Status = DateParseStatus.DateTooOld };
                }
                if (parsedDate.Year > currentYear)
                {
                    return new DateParseResult { Status = DateParseStatus.DateTooFarInFuture };
                }
                return new DateParseResult { Date = parsedDate, Status = DateParseStatus.Success };
            }

            // If YYYYMMDD fails, try MM/dd/yyyy format
            if (DateTime.TryParseExact(value, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                // Now apply validation rules
                if (parsedDate.Year < YearPropertyTaxIntroducedInTexas)
                {
                    return new DateParseResult { Status = DateParseStatus.DateTooOld };
                }
                if (parsedDate.Year > currentYear)
                {
                    return new DateParseResult { Status = DateParseStatus.DateTooFarInFuture };
                }
                return new DateParseResult { Date = parsedDate, Status = DateParseStatus.Success };
            }

            // If both formats fail, check if the string contains any digits.
            if (value.IndexOfAny("0123456789".ToCharArray()) != -1)
            {
                return new DateParseResult { Status = DateParseStatus.InvalidFormat };
            }

            // If the string contains no digits, it's not a date, so no error is needed.
            return new DateParseResult { Status = DateParseStatus.Success, Date = null };
        }
        
        private static void PopulateJudgmentFromYear(DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var value = !(intermediateFileAccount.JudgmentFromYear is null) ? intermediateFileAccount.JudgmentFromYear.Trim() : "";
            if (value.Length != 4 || value == "0000")
            {
                value = null;
            }
            else
            {
                if (!int.TryParse(value, out var intValue) || intValue < YearPropertyTaxIntroducedInTexas || intValue > currentYear)
                {
                    LogMessage(NotificationSeverity.Error,
                        intermediateFileAccount,
                        "Invalid judgment from year = " + value,
                        dataloadAccountTaxRecord);
                    return;
                }
            }

            dataloadAccountTaxRecord.JudgmentFromYear = value;
        }

        private static void PopulateJudgmentToYear(DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var value = !(intermediateFileAccount.JudgmentToYear is null) ? intermediateFileAccount.JudgmentToYear.Trim() : "";
            if (value.Length != 4 || value == "0000")
            {
                value = null;
            }
            else
            {
                if (!int.TryParse(value, out var intValue) || intValue < YearPropertyTaxIntroducedInTexas || intValue > currentYear)
                {
                    LogMessage(NotificationSeverity.Error,
                        intermediateFileAccount,
                        "Invalid judgment to year = " + value,
                        dataloadAccountTaxRecord);
                    return;
                }
            }

            dataloadAccountTaxRecord.JudgmentToYear = value;
        }

        private static void PopulateJurisCauseNumber([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.JurisCause = !(intermediateFileAccount.JurisCause is null) ? intermediateFileAccount.JurisCause.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.JurisCause, "JurisCause", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static readonly char[] IllegalChars = { '|', '\n', '\r' };

        private static void CheckForIllegalCharacters([CanBeNull] string value, string label, MapoutFileRecord intermediateFileAccount, DataloadAccountTaxRecord dataloadAccountTaxRecord)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            var index = value.IndexOfAny(IllegalChars);
            if (index == -1)
            {
                return;
            }

            var illegalChar = value[index];
            string errorMessage = null;

            switch (illegalChar)
            {
                case '|':
                    errorMessage = $"Field {label} contains an embedded PIPE (|)";
                    break;
                case '\n':
                case '\r':
                    errorMessage = $"Field {label} contains an embedded NEWLINE";
                    break;
            }

            System.Diagnostics.Debug.Assert(errorMessage != null, nameof(errorMessage) + " != null");
            LogMessage(NotificationSeverity.Error, intermediateFileAccount, errorMessage, dataloadAccountTaxRecord);
        }

        private static void PopulateJurisdictionCode([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.JurisdictionCode = !(intermediateFileAccount.JurisdictionCode is null) ? intermediateFileAccount.JurisdictionCode.Trim() : "";
        }

        private static void PopulateLeaseType([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.LeaseType = !(intermediateFileAccount.LegalInfo?.LeaseType is null) ? intermediateFileAccount.LegalInfo.LeaseType.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.LeaseType, "LeaseType", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateLegalDescription([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.LegalDescription = intermediateFileAccount.LegalDescription is null ? "" : GetLegalDescriptionCharacters_1(intermediateFileAccount.LegalDescription, dataloadAccountTaxRecord, intermediateFileAccount);
        }

        private static string GetLegalDescriptionCharacters_1(string input,
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount)
        {
            if (input.Length == 0)
            {
                return input;
            }

            var chars = new char[input.Length];
            var lastIndex = -1;
            var lastWasWhiteSpace = false;
            foreach (var ch in input)
            {
                switch (ch)
                {
                    case '\r':
                    case '\n':
                    case '\t':
                    case (char)0x00:
                    case (char)0x0c:
                    case ' ':
                        if (lastIndex == -1)
                        {
                            continue; // trim start
                        }

                        chars[++lastIndex] = ' ';
                        lastWasWhiteSpace = true;
                        break;
                    case '|':
                        LogMessage(NotificationSeverity.Error, intermediateFileAccount, "Field LegalDescription contains an embedded PIPE (|)", dataloadAccountTaxRecord);
                        return "";
                    default:
                        if (ch > ' ' && ch <= '~')
                        {
                            chars[++lastIndex] = ch;
                        }

                        lastWasWhiteSpace = false;
                        break;
                }
            }

            if (lastIndex == -1)
            {
                return "";
            }

            return new string(chars, 0, lastWasWhiteSpace ? lastIndex : lastIndex + 1);
        }

        private static void PopulateLegalInfo([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            PopulateAcres(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateTract(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateBlock(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateLot(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateAddition(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMineralInterest(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateTypeInterest(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateDecimalInterest(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateLeaseType(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMineralLeaseNumber(dataloadAccountTaxRecord, intermediateFileAccount);
        }

        private static void PopulateLot([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.Lot = !(intermediateFileAccount.LegalInfo?.Lot is null) ? intermediateFileAccount.LegalInfo.Lot.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Lot, "Lot", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateMailingAddress([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            PopulateMailingStreet(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMailingCity(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMailingState(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMailingZipCode(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateMailingZipPlus(dataloadAccountTaxRecord, intermediateFileAccount);
        }

        private static void PopulateMailingCity([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.MailingAddress?.City is null)
            {
                dataloadAccountTaxRecord.MailingCity = "";
                return;
            }

            dataloadAccountTaxRecord.MailingCity = Replace_00_0a_0c_0d_with_space__report_pipes_trim(intermediateFileAccount.MailingAddress.City, "MailingCity", dataloadAccountTaxRecord, intermediateFileAccount);
        }

        [CanBeNull]
        private static string Replace_00_0a_0c_0d_with_space__report_pipes_trim(string input,
            string fieldName,
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount)
        {
            if (input.Length == 0)
            {
                return input;
            }

            var chars = new char[input.Length];
            var lastIndex = -1;
            foreach (var ch in input)
            {
                switch (ch)
                {
                    case (char)0x00:
                    case '\n':
                    case (char)0x0c:
                    case '\r':
                    case ' ':
                        if (lastIndex == -1)
                        {
                            continue; // trim start
                        }

                        chars[++lastIndex] = ' ';
                        break;
                    case '|':
                        LogMessage(NotificationSeverity.Error, intermediateFileAccount, "Field " + fieldName + " contains an embedded PIPE (|)", dataloadAccountTaxRecord);
                        return null;
                    default:
                        chars[++lastIndex] = ch;
                        break;
                }
            }

            if (lastIndex == -1)
            {
                return "";
            }

            return new string(chars, 0, lastIndex + 1).TrimEnd();
        }

        private static void PopulateMailingState([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.MailingState = !(intermediateFileAccount.MailingAddress?.State is null) ? intermediateFileAccount.MailingAddress.State.Trim() : "";
            if (dataloadAccountTaxRecord.MailingState.Length > 2)
            {
                LogMessage(NotificationSeverity.Info,
                    intermediateFileAccount,
                    "State longer than 2 = " + dataloadAccountTaxRecord.MailingState,
                    dataloadAccountTaxRecord);
            }

            CheckForIllegalCharacters(dataloadAccountTaxRecord.MailingState, "MailingState", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateMailingStreet([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var street = !(intermediateFileAccount.MailingAddress?.Street is null) ? intermediateFileAccount.MailingAddress.Street.Trim() : "";
            var careOf = !(intermediateFileAccount.MailingAddress?.CareOf is null) ? intermediateFileAccount.MailingAddress.CareOf.Trim() : "";
            var value = (street + " " + careOf).Trim();
            //			if (value.Length > 0 && value[0] == '%') // c/o abbreviation
            //			{
            //				LogMessage(NotificationSeverity.Info, intermediateFileAccount,
            //					"% in Mailing Street = " + value);
            //			}

            if (value.Length > MaxMailingStreetLength)
            {
                LogMessage(NotificationSeverity.Info,
                    intermediateFileAccount,
                    "Street longer than " + MaxMailingStreetLength + " = " + value,
                    dataloadAccountTaxRecord);
            }

            dataloadAccountTaxRecord.MailingStreet = value;
            CheckForIllegalCharacters(dataloadAccountTaxRecord.MailingStreet, "MailingStreet", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateMailingZipCode([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.MailingAddress is null)
            {
                return; // null value
            }

            if (string.IsNullOrEmpty(intermediateFileAccount.MailingAddress.ZipCode))
            {
                dataloadAccountTaxRecord.MailingZipCode = "";
                return;
            }

            var zipCode = GetNonNegativeValueIgnoreLeadingAndTrailingSpaceReportNonDigits(intermediateFileAccount.MailingAddress.ZipCode,
                5,
                "MailingZipCode",
                dataloadAccountTaxRecord,
                intermediateFileAccount);

            dataloadAccountTaxRecord.MailingZipCode = zipCode == 0 || zipCode is null ? null : zipCode.Value.ToString("00000");
        }

        [CanBeNull]
        private static int? GetNonNegativeValueIgnoreLeadingAndTrailingSpaceReportNonDigits(string input,
            int maxDigits,
            string fieldName,
            DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount)
        {
            // Trim leading/trailing whitespace once at the beginning
            var trimmedInput = input.Trim();

            if (string.IsNullOrWhiteSpace(trimmedInput))
            {
                return null;
            }

            // Use TryParse for robust and efficient parsing
            if (int.TryParse(trimmedInput, out var result))
            {
                // Check for non-negative, max length, and leading zeros
                if (result >= 0 && trimmedInput.Length <= maxDigits &&
                    (result != 0 || trimmedInput == "0"))
                {
                    return result;
                }

                // Handle cases that TryParse succeeded but still invalid
                // E.g., numbers with leading zeros that aren't '0'
                if (trimmedInput.Length > maxDigits)
                {
                    LogMessage(NotificationSeverity.Info, intermediateFileAccount, fieldName + " '" + input + "' is longer than " + maxDigits + " characters", dataloadAccountTaxRecord);
                    return null;
                }
            }

            // Fallback for non-digit characters
            LogMessage(NotificationSeverity.Info,
                intermediateFileAccount,
                fieldName + " '" + input + "' contains non-digits",
                dataloadAccountTaxRecord);
            return null;
        }
        private static void PopulateMailingZipPlus([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.MailingAddress is null)
            {
                return; // null value
            }

            if (string.IsNullOrEmpty(intermediateFileAccount.MailingAddress.ZipPlus))
            {
                dataloadAccountTaxRecord.MailingZipPlus = "";
                return;
            }

            var zipPlus = GetNonNegativeValueIgnoreLeadingAndTrailingSpaceReportNonDigits(intermediateFileAccount.MailingAddress.ZipPlus,
                4,
                "MailingZipPlus",
                dataloadAccountTaxRecord,
                intermediateFileAccount);

            dataloadAccountTaxRecord.MailingZipPlus = zipPlus == 0 || zipPlus is null ? null : zipPlus.Value.ToString("0000");
        }

        private static void PopulateMaintenanceOperationsTax([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.MaintenanceOperationsTax = intermediateFileAccount.MaintenanceOperationsTax;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.MaintenanceOperationsTax.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.MaintenanceOperationsTax.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateMineralInterest([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.MineralInterest = intermediateFileAccount.LegalInfo?.MineralInterest;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.MineralInterest.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.MineralInterest.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateMineralLeaseNumber([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.MineralLeaseNumber = intermediateFileAccount.LegalInfo?.MineralLeaseNumber;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.MineralLeaseNumber.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.MineralLeaseNumber.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulateName([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var name1 = GetName1(intermediateFileAccount.Name1, dataloadAccountTaxRecord.AccountNumber);
            var name2 = GetName2(intermediateFileAccount.Name2, name1, intermediateFileAccount.MailingAddress?.Street, intermediateFileAccount.AccountNumber);
            if (name2.Length == 0)
            {
                name2 = null;
            }

            dataloadAccountTaxRecord.Name1 = name1;
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Name1, "Name1", intermediateFileAccount, dataloadAccountTaxRecord);
            dataloadAccountTaxRecord.Name2 = name2;
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Name2, "Name2", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static string GetName2(string dataloadName2, string name1, [CanBeNull] string dataloadMailingAddressStreet, string finalAccountNumber)
        {
            var result = dataloadName2 ?? "";
            if (result.Length != 0)
            {
                result = result.Replace("  *", " ");
                result = ReduceWhiteSpace(result);
            }

            if (name1 == "SUSPENSE")
            {
                var mailingStreet = !(dataloadMailingAddressStreet is null) ? dataloadMailingAddressStreet.Trim() : "";
                if (mailingStreet.Length == 0 && result.Length == 0)
                {
                    result = finalAccountNumber;
                }
            }

            return result;
        }

        private static string GetName1(string dataloadName1, string finalAccountNumber)
        {
            var result = dataloadName1 ?? "";
            if (result.Length != 0)
            {
                result = result.Replace("  *", " ");
                result = ReduceWhiteSpace(result);
            }

            if (result.Length == 0)
            {
                result = "BLANK NAME FIELD " + finalAccountNumber;
            }

            return result;
        }

        private static string ReduceWhiteSpace(string input)
        {
            if (input.Length == 0)
            {
                return input;
            }

            var chars = new char[input.Length];
            var lastWasWhiteSpace = true; // handle trim start
            var lastIndex = -1;
            foreach (var ch in input)
            {
                if (!char.IsWhiteSpace(ch))
                {
                    lastWasWhiteSpace = false;
                    chars[++lastIndex] = ch;
                }
                else
                {
                    if (lastWasWhiteSpace)
                    {
                        continue;
                    }

                    lastWasWhiteSpace = true;
                    chars[++lastIndex] = ch;
                }
            }

            if (lastIndex == -1)
            {
                return "";
            }

            return new string(chars, 0, lastWasWhiteSpace ? lastIndex : lastIndex + 1);
        }

        private static void PopulateOriginalTax([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.OriginalTax = intermediateFileAccount.OriginalTax;
            if (intermediateFileAccount.ColumnsWithErrors.Count > 0 &&
                intermediateFileAccount.ColumnsWithErrors.TryGetValue(MapoutFileColumn.OriginalTax.Key,
                    out var originalValue) && originalValue.Length > 0)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid " + MapoutFileColumn.OriginalTax.Key + " = '" + originalValue + "'",
                    dataloadAccountTaxRecord);
            }
        }

        private static void PopulatePaidIndicator(DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.PaidIndicator is null) ? intermediateFileAccount.PaidIndicator.Trim() : "";
            if (value != "Y" && value != "H" && value != "Q")
            {
                var holdIndicator = intermediateFileAccount.HoldIndicator?.Trim();
                value = holdIndicator == "Q" ? "Q" : "N";
            }

            dataloadAccountTaxRecord.PaidIndicator = value;
        }

        private static void PopulatePayoutDate(DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var year = !(intermediateFileAccount.PayoutYear is null) ? intermediateFileAccount.PayoutYear.Trim() : "";
            var month = !(intermediateFileAccount.PayoutMonth is null) ? intermediateFileAccount.PayoutMonth.Trim() : "";
            var day = !(intermediateFileAccount.PayoutDay is null) ? intermediateFileAccount.PayoutDay.Trim() : "";
            if (year.Length == 0 && month.Length == 0 && day.Length == 0)
            {
                return;
            }

            if (!int.TryParse(year, out var yearParsed) || yearParsed < YearPropertyTaxIntroducedInTexas)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid payout year = '" + year + "'",
                    dataloadAccountTaxRecord);
                return;
            }

            if (yearParsed > currentYear)
            {
                LogMessage(NotificationSeverity.Warning,
                    intermediateFileAccount,
                    "Invalid future payout year = '" + year + "'.",
                    dataloadAccountTaxRecord);
                return;
            }

            if (yearParsed == 0)
            {
                return;
            }

            if (!int.TryParse(month, out var monthParsed) || monthParsed < 1 || monthParsed > 12)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid payout month = " + month,
                    dataloadAccountTaxRecord);
                return;
            }

            if (!int.TryParse(day, out var dayParsed) || dayParsed < 1 || dayParsed > 31)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid payout day = " + day,
                    dataloadAccountTaxRecord);
                return;
            }

            if (DateTime.DaysInMonth(yearParsed, monthParsed) < dayParsed)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    "Invalid payout date = '" + month + "/" + day + "/" + year + "'",
                    dataloadAccountTaxRecord);
            }
            else
            {
                dataloadAccountTaxRecord.PayoutDate = $"{monthParsed:00}/{dayParsed:00}/{yearParsed:0000}";
            }
        }

        private static void PopulatePropertyLoadCommentAndBankruptcy([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var bankruptcy = !(intermediateFileAccount.Bankruptcy is null) ? intermediateFileAccount.Bankruptcy.Trim() : "";
            var comment = !(intermediateFileAccount.Comment is null) ? intermediateFileAccount.Comment.Trim() : "";
            var dismissedInComment = comment.Contains("BK DISMISSED");
            if (bankruptcy.Length > 0)
            {
                if (bankruptcy == "DISMISSED")
                {
                    bankruptcy = null;
                    if (!dismissedInComment)
                    {
                        comment = (comment + " BK DISMISSED").Trim();
                    }
                }
            }
            else
            {
                bankruptcy = null;
            }

            dataloadAccountTaxRecord.Bankruptcy = bankruptcy;
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Bankruptcy, "Bankruptcy", intermediateFileAccount, dataloadAccountTaxRecord);
            dataloadAccountTaxRecord.PropertyLoadComment = comment;
            CheckForIllegalCharacters(dataloadAccountTaxRecord.PropertyLoadComment, "PropertyLoadComment", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulatePropertyType([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.PropertyType is null) ? intermediateFileAccount.PropertyType.Trim() : "";
            switch (value)
            {
                case "H":
                case "O":
                case "P":
                case "R":
                case "X":
                    break;
                case "M":
                    value = "H";
                    break;
                default:
                    value = "U";
                    break;
            }

            dataloadAccountTaxRecord.PropertyType = value;
        }

        private static void PopulateReceipt([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.Receipt = !(intermediateFileAccount.Receipt is null) ? intermediateFileAccount.Receipt.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Receipt, "Receipt", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateReturnIndicator([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var value = !(intermediateFileAccount.ReturnIndicator is null) ? intermediateFileAccount.ReturnIndicator.Trim() : "";
            if (value != "Y" && value != "M")
            {
                value = "N";
            }

            dataloadAccountTaxRecord.ReturnIndicator = value;
        }

        private static void PopulateRollbackIndicator(DataloadAccountTaxRecord dataloadAccountTaxRecord,
            MapoutFileRecord intermediateFileAccount)
        {
            var value = intermediateFileAccount.RollbackSupIndicator?.Trim();
            if (value != "S" && value != "T")
            {
                value = "N";
            }

            dataloadAccountTaxRecord.RollbackIndicator = value;
        }

        private static void PopulateSelectFlag([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.SelectFlag = !(intermediateFileAccount.SueIndicator is null) ? intermediateFileAccount.SueIndicator.Trim() : "";
        }

        private static void PopulateSitusAddress([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            PopulateSitusStreet(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateSitusCity(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateSitusState(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateSitusZipCode(dataloadAccountTaxRecord, intermediateFileAccount);
            PopulateSitusZipPlus(dataloadAccountTaxRecord, intermediateFileAccount);
        }

        private static void PopulateSitusCity([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.SitusAddress?.City is null)
            {
                dataloadAccountTaxRecord.SitusCity = "";
                return;
            }

            dataloadAccountTaxRecord.SitusCity = Replace_00_0a_0c_0d_with_space__report_pipes_trim(intermediateFileAccount.SitusAddress.City, "SitusCity", dataloadAccountTaxRecord, intermediateFileAccount);
        }

        private static void PopulateSitusState([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.SitusState = !(intermediateFileAccount.SitusAddress?.State is null) ? intermediateFileAccount.SitusAddress.State.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.SitusState, "SitusState", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateSitusStreet([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            var street = !(intermediateFileAccount.SitusAddress?.Street is null) ? intermediateFileAccount.SitusAddress.Street.Trim() : "";
            var careOf = !(intermediateFileAccount.SitusAddress?.CareOf is null) ? intermediateFileAccount.SitusAddress.CareOf.Trim() : "";
            dataloadAccountTaxRecord.SitusStreet = (street + " " + careOf).Trim();
            CheckForIllegalCharacters(dataloadAccountTaxRecord.SitusStreet, "SitusStreet", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateSitusZipCode([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.SitusAddress is null)
            {
                return; // null value
            }

            if (string.IsNullOrEmpty(intermediateFileAccount.SitusAddress.ZipCode))
            {
                dataloadAccountTaxRecord.SitusZipCode = null;
                return;
            }

            var zipCode = GetNonNegativeValueIgnoreLeadingAndTrailingSpaceReportNonDigits(intermediateFileAccount.SitusAddress.ZipCode,
                5,
                "SitusZipCode",
                dataloadAccountTaxRecord,
                intermediateFileAccount);

            dataloadAccountTaxRecord.SitusZipCode = zipCode == 0 || zipCode is null ? null : zipCode.Value.ToString("00000");
        }

        private static void PopulateSitusZipPlus([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            if (intermediateFileAccount.SitusAddress is null)
            {
                return; // null value
            }

            if (string.IsNullOrEmpty(intermediateFileAccount.SitusAddress.ZipPlus))
            {
                dataloadAccountTaxRecord.SitusZipPlus = null;
                return;
            }

            var zipPlus = GetNonNegativeValueIgnoreLeadingAndTrailingSpaceReportNonDigits(intermediateFileAccount.SitusAddress.ZipPlus,
                4,
                "SitusZipPlus",
                dataloadAccountTaxRecord,
                intermediateFileAccount);

            dataloadAccountTaxRecord.SitusZipPlus = zipPlus == 0 || zipPlus is null ? null : zipPlus.Value.ToString("0000");
        }

        private static void PopulateSubjurisdictionCode([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.SubjurisdictionCode = !(intermediateFileAccount.SubjurisdictionCode is null) ? intermediateFileAccount.SubjurisdictionCode.Trim() : "";
        }

        private static void PopulateTaxRollKey([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.TaxRollKey = !(intermediateFileAccount.TaxRollKey is null) ? intermediateFileAccount.TaxRollKey.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.TaxRollKey, "TaxRollKey", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateTaxYear(
            [NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount,
            int currentYear)
        {
            var taxYearString = intermediateFileAccount.TaxYear?.Trim() ?? string.Empty;

            // Always set the DataloadAccountTaxRecord.TaxYear to the original value for logging/reporting
            dataloadAccountTaxRecord.TaxYear = taxYearString;
            dataloadAccountTaxRecord.TaxYearAsInt = null; // Default to null for invalid years

            if (!int.TryParse(taxYearString, out var year))
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    $"Invalid Tax Year: '{taxYearString}' - not a valid number.",
                    dataloadAccountTaxRecord);
            }
            else if (year < YearPropertyTaxIntroducedInTexas || year >= currentYear)
            {
                LogMessage(NotificationSeverity.Error,
                    intermediateFileAccount,
                    $"Invalid Tax Year: '{taxYearString}' - year out of range.",
                    dataloadAccountTaxRecord);
            }
            else
            {
                dataloadAccountTaxRecord.TaxYearAsInt = year;
            }
        }
        private static void PopulateTract([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord, [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.Tract = !(intermediateFileAccount.LegalInfo?.Tract is null) ? intermediateFileAccount.LegalInfo.Tract.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.Tract, "Tract", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        private static void PopulateTypeInterest([NotNull] DataloadAccountTaxRecord dataloadAccountTaxRecord,
            [NotNull] MapoutFileRecord intermediateFileAccount)
        {
            dataloadAccountTaxRecord.TypeInterest = !(intermediateFileAccount.LegalInfo?.TypeInterest is null) ? intermediateFileAccount.LegalInfo.TypeInterest.Trim() : "";
            CheckForIllegalCharacters(dataloadAccountTaxRecord.TypeInterest, "TypeInterest", intermediateFileAccount, dataloadAccountTaxRecord);
        }

        protected override IEnumerable<DataloadAccountTaxRecord> Handle(Request request)
        {
            return Convert(request.Accounts, request.SourceFile);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<DataloadAccountTaxRecord>>
        {
            public Request([NotNull] IEnumerable<MapoutFileRecord> accounts, string sourceFile)
            {
                Accounts = accounts;
                SourceFile = sourceFile;
            }

            [NotNull]
            public IEnumerable<MapoutFileRecord> Accounts { get; }
            public string SourceFile { get; }
        }
    }
}