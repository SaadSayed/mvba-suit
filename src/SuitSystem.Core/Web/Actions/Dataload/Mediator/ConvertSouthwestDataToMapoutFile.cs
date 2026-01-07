using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

using CsvHelper.Configuration;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertSouthwestDataToMapoutFile : RequestHandler<ConvertSouthwestDataToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertSouthwestDataToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
            _fileSystemService = fileSystemService;
        }

        private void Convert(string jurisdictionCode, string dataloadFileDateStr, string dataFile, string maxTaxYearWanted, int mapYear9999To, Action<MapoutFileRecord> write, ConvertedClientFileInfo convertedClientFileInfo)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var businessStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressBusinessStringMatches.Request()).Result);
            var addressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressStreetStringMatches.Request()).Result);
            var commentStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCommentStringMatches.Request()).Result);
            var careOfStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCareOfStringMatches.Request()).Result);
            var undeliverableStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result);
            var foreignAddressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressForeignAddressStringMatches.Request()).Result);

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionCode);
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode.ToLower()).ToHashSet();
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes);

            var cityStateZipList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipList);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");
            {
                var toWrite = new List<MapoutFileRecord>();

                void WriteAndClearToWrite()
                {
                    MappingFileTools.Write(toWrite, maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                var firstLine = FileType.GetFirstLine(dataFile);
                var subType = SouthwestDataDataColumn.GetSubType(firstLine);
                if (subType == SouthwestDataDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type."));
                    return;
                }

                var accountsSeen = new Dictionary<string, int>();
                foreach (var line in ReadFileLines(dataFile, subType, _fileSystemService, _mediator)
                             .Select((x, i) => new DataloadFileLine(x, i, y => SouthwestDataDataColumn.GetField(subType, y), subType == SouthwestDataDataColumn.SubType.Csv ? DataColumnTools.GetCsvFieldValues(x) : x.Split('|')))
                             .Skip(1)
                             .OrderBy(x => x.GetValue(SouthwestDataDataColumn.FieldNames.AccountNumber).StringValue))
                {
//					if (line.LineNumber < 14838)
                    // {
                    // 	continue;
                    // }
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var notification = SouthwestDataDataColumn.VerifyColumns(line);
                    if (!notification.IsValid)
                    {
                        var messageFormatString = "On line " + line.LineNumber + ": " + notification;
                        convertedClientFileInfo.Notification.Add(notification.HasErrors
                            ? Notification.ErrorFor(messageFormatString)
                            : Notification.WarningFor(messageFormatString));
#if DEBUG
                        Console.Error.WriteLine(messageFormatString);
#endif
                        continue;
                    }

                    var amountsToEmit = new[] { new[] { SouthwestDataDataColumn.FieldNames.AmountDue, SouthwestDataDataColumn.FieldNames.Paid }, new[] { SouthwestDataDataColumn.FieldNames.LateFee, SouthwestDataDataColumn.FieldNames.LatePaid } }
                        .Select(x => new AmountAndType(line.GetValue(x[0]).GetDecimalValue(0) - line.GetValue(x[1]).TryGetDecimalValue(0) ?? 0m, x[0]))
                        .Where(x => x.AmountDue > 0)
                        .ToList();

                    foreach (var amountToEmit in amountsToEmit)
                    {
                        var accountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(line.GetValue(SouthwestDataDataColumn.FieldNames.AccountNumber).StringValue, jurisdictionCode);
                        var rec = new MapoutFileRecord
                        {
                            Id = line.LineNumber.ToString(),
                            JurisdictionCode = jurisdictionCode,
                            AccountNumber = accountNumber,
                            GeoNumber = line.GetValue(SouthwestDataDataColumn.FieldNames.GeoNumber).StringValue,
                            TaxYear = line.GetValue(SouthwestDataDataColumn.FieldNames.TaxYear).StringValue
                        };

                        if (!accountsSeen.ContainsKey(rec.AccountNumber))
                        {
                            WriteAndClearToWrite();
                            toWrite.Add(rec);
                            accountsSeen.Add(rec.AccountNumber, 10 * (1 + accountsSeen.Count));
                        }
                        else
                        {
                            toWrite.Add(rec);
                        }

                        rec.TaxRollKey = accountsSeen[rec.AccountNumber].ToString().PadLeft(6, '0');
                        rec.FileDate = sLastUpdate;

                        DoPostProcessing(accountNumber,
                            line,
                            rec,
                            convertedClientFileInfo,
                            fileDate,
                            amountToEmit,
                            mapYear9999To,
                            subjurisdictionCodeMap,
                            propertyTypeCodeMap,
                            subjurisdictionCache,
                            ignoredSubjurisdictionCodes,
                            jurisdiction);
                        FixAddressAndSetReturnIndicator(
                            line,
                            rec,
                            convertedClientFileInfo.Notification,
                            cityZipToStateCodeLookup,
                            cityToStateCodeLookup,
                            zipToCityLookup,
                            addressStringMatches,
                            commentStringMatches,
                            careOfStringMatches,
                            businessStringMatches,
                            undeliverableStringMatches,
                            foreignAddressStringMatches);
                    }
                }

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);
        }

        public static IEnumerable<string> ReadFileLines(string dataFile, SouthwestDataDataColumn.SubType subType, IFileSystemService fileSystemService, IMediator mediator)
        {
            if (subType == SouthwestDataDataColumn.SubType.Csv)
            {
                using (var stream = fileSystemService.OpenRead(dataFile))
                {
                    var csvConfiguration = new CsvConfiguration(CultureInfo.CurrentCulture)
                    {
                        HasHeaderRecord = false,
                        InjectionOptions = InjectionOptions.None,
                        LineBreakInQuotedFieldIsBadData = false
                    };
                    var csv = new CsvHelper.CsvReader(new StreamReader(new BufferedStream(stream, 4096)), csvConfiguration);
                    while (csv.Read())
                    {
                        var line = new StringBuilder();
                        IDictionary<string, object> fieldValues = csv.GetRecord<dynamic>();

                        var csvFieldValues = fieldValues.Values.Cast<string>().ToArray();

                        for (var i = 0; i < csvFieldValues.Length; i++)
                        {
                            var value = csvFieldValues[i].Replace("\r\n", " ");
                            if (i > 0)
                            {
                                line.Append(',');
                            }

                            line.Append(Csv.Escape(value));
                        }

                        yield return line.ToString();
                    }
                }
            }
            else
            {
                var expectedNumberOfColumns = SouthwestDataDataColumn.GetAll().Count();
                var prevLine = "";
                foreach (var line in mediator.Send(new ReadLinesFromFile.Request(dataFile)).Result)
                {
                    var parts = line.Split('|');
                    if (parts.Length < expectedNumberOfColumns)
                    {
                        if (prevLine.Length == 0)
                        {
                            prevLine = line;
                        }
                        else
                        {
                            prevLine += " " + line;
                            parts = prevLine.Split('|');
                            if (parts.Length == expectedNumberOfColumns)
                            {
                                yield return prevLine;
                                prevLine = "";
                            }
                        }

                        continue;
                    }

                    if (prevLine.Length > 0)
                    {
                        yield return prevLine;
                        prevLine = "";
                    }

                    yield return line;
                }

                if (prevLine.Length > 0)
                {
                    yield return prevLine;
                }
            }
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime currentDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
        }

        private static void DoPostProcessing(
            string recAccountNumber,
            DataloadFileLine line,
            MapoutFileRecord rec,
            ConvertedClientFileInfo convertedClientFileInfo,
            DateTime fileDate,
            AmountAndType amountToEmit,
            int yearReplacementFor9999,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            var taxYear = rec.TaxYear.ToInt32();
            if (taxYear == 9999)
            {
                taxYear = yearReplacementFor9999;
                rec.TaxYear = taxYear.ToString();
            }

            rec.BaseTax = amountToEmit.AmountDue;
            rec.MaintenanceOperationsTax = rec.InterestSinkingTax = rec.OriginalTax = 0;

            {
                // scope local vars
                var jurisdictionKey = rec.JurisdictionCode;
                var theirSubjurisdictionCode = line.GetValue(SouthwestDataDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                (rec.SubjurisdictionCode, rec.IsBpp) = GetSubjurisdictionCodeAndIsBpp(taxYear, jurisdictionKey, theirSubjurisdictionCode, amountToEmit, convertedClientFileInfo, subjurisdictionCodeMap, recAccountNumber);
                var delinquencyDate = line.GetValue(SouthwestDataDataColumn.FieldNames.DelinquencyDate, false);
                var riResult = GetRollbackIndicator(delinquencyDate, taxYear, convertedClientFileInfo.Notification, recAccountNumber);
                if (!(riResult is null))
                {
                    rec.RollbackSupIndicator = riResult.RollbackIndicator;
                    rec.RollbackSupDate = riResult.RollbackDate;
                }

                var isPersonal = line.GetValue(SouthwestDataDataColumn.FieldNames.IsPersonal).GetBooleanValue();
                var a = recAccountNumber.Substring(0, 1);
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(a, jurisdictionKey, isPersonal, line.LineNumber, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                rec.PropertyType = propertyType;
                if (!(rec.SubjurisdictionCode is null) && rec.SubjurisdictionCode != "X")
                {
                    if (!subjurisdictionCache.ContainsKey(Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode)))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Subjurisdiction " + rec.SubjurisdictionCode + " was used for account " + recAccountNumber + " due to a converter rule - that subjurisdiction needs to be created."));
                        subjurisdictionCache.Add(new Subjurisdiction { SubjurisdictionCode = rec.SubjurisdictionCode, Jurisdiction = jurisdiction });
                    }
                    else if (flag3311)
                    {
                        if (subjurisdictionCache.Get(Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode)).Fee3311Enabled)
                        {
                            rec.Law3311Flag = "Y";
                        }
                    }
                }

                var ownerInterest = line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerInterest).StringValue;
                var legal = line.GetValue(SouthwestDataDataColumn.FieldNames.Legal).StringValue;
                rec.LegalDescription = GetLegalDescription(rec.PropertyType, ownerInterest, legal);
            }

            {
                // scope local vars
                var isInstall = line.GetValue(SouthwestDataDataColumn.FieldNames.IsInstall).GetBooleanValue();
                var isDefer = line.GetValue(SouthwestDataDataColumn.FieldNames.IsDefer).GetBooleanValue();
                var paymentPlan = line.GetValue(SouthwestDataDataColumn.FieldNames.PaymentPlan).StringValue;
                var isInterestOnly = line.GetValue(SouthwestDataDataColumn.FieldNames.IsInterestOnly).GetBooleanValue();
                rec.HoldIndicator = GetHoldIndicator(isInstall, isDefer, paymentPlan, isInterestOnly);
                rec.Comment = GetComment(rec.JurisdictionCode, paymentPlan, isInterestOnly);
                var isQuarterPay = line.GetValue(SouthwestDataDataColumn.FieldNames.IsQuarterPay).GetBooleanValue();
                var isSplit = line.GetValue(SouthwestDataDataColumn.FieldNames.IsSplit).GetBooleanValue();
                rec.PaidIndicator = GetPaidIndicator(isQuarterPay, isSplit, paymentPlan, taxYear, fileDate);
                var isBankruptcy = line.GetValue(SouthwestDataDataColumn.FieldNames.IsBankrupt).GetBooleanValue();
                var bankruptcyNumber = line.GetValue(SouthwestDataDataColumn.FieldNames.BankruptNum).StringValue;
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(isBankruptcy, bankruptcyNumber);
                var isSuit = line.GetValue(SouthwestDataDataColumn.FieldNames.IsSuit).GetBooleanValue();
                var suitNumber = line.GetValue(SouthwestDataDataColumn.FieldNames.SuitNum).StringValue;
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : GetCause(isSuit, suitNumber);
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        [CanBeNull]
        private static RollbackPair GetRollbackIndicator(DataloadFileFieldValue delinquencyDate, int taxYear, Notification notification, string accountNumber)
        {
            var delinquencyDateStringValue = delinquencyDate.StringValue;
            if (delinquencyDateStringValue.Trim().Length == 0 || delinquencyDateStringValue == "1/1/1900")
            {
                return null;
            }

            var isNormalNextYear = delinquencyDateStringValue.StartsWith("2/1/" + (taxYear + 1));
            if (isNormalNextYear)
            {
                return null;
            }

            var parsedDate = delinquencyDate.TryGetDate();
            if (!parsedDate.HasValue)
            {
                return null;
            }

            if (parsedDate < new DateTime(taxYear + 1, 2, 1))
            {
                notification.Add(Notification.InfoFor("Rollback - ignoring probable bad data of delinquency date " + delinquencyDate + " for tax record with year " + taxYear + " for account " + accountNumber + " on line " + delinquencyDate.LineNumber + "."));
                return null; // bad data
            }

            // yyyymmdd
            var date = parsedDate.Value.ToString("yyyyMMdd");
            return new RollbackPair("S", date);
        }

        [CanBeNull]
        private static string GetBankruptcyCode(bool isBankruptcy, string bankruptcyNumber)
        {
            if (!isBankruptcy)
            {
                return null;
            }

            return bankruptcyNumber.Length > 0 ? bankruptcyNumber : "BANKRUPTCY";
        }

        [CanBeNull]
        private static string GetCause(bool isSuit, string suitNumber)
        {
            if (!isSuit)
            {
                return null;
            }

            return suitNumber.Length > 0 ? suitNumber : "SUIT";
        }

        [CanBeNull]
        private static string GetPaidIndicator(bool isQuarterPay, bool isSplit, string paymentPlan, int taxYear, DateTime fileDate)
        {
            if (isQuarterPay || paymentPlan == "Q")
            {
                return "Q";
            }

            if (isSplit)
            {
                var halfPayDelinquencyDate = new DateTime(taxYear + 1, 8, 1);
                if (fileDate < halfPayDelinquencyDate)
                {
                    return "H";
                }
            }

            return null;
        }

        [CanBeNull]
        private static string GetComment(string jurisdictionKey, string paymentPlan, bool isInterestOnly)
        {
            if (jurisdictionKey == "L165AD")
            {
                if (paymentPlan == "H")
                {
                    return "SPLIT PAYMENT";
                }
            }

            if (isInterestOnly)
            {
                if (jurisdictionKey == "L077AD" ||
                    jurisdictionKey == "L102" ||
                    jurisdictionKey == "L102AD" ||
                    jurisdictionKey == "L195AD" ||
                    jurisdictionKey == "L200" ||
                    jurisdictionKey == "L215")
                {
                    return "Interest Only";
                }

                return "Interest";
            }

            return null;
        }

        [CanBeNull]
        private static string GetHoldIndicator(bool isInstall, bool isDefer, string paymentPlan, bool isInterestOnly)
        {
            if (isDefer)
            {
                return "O";
            }

            if (isInterestOnly)
            {
                return "R";
            }

            var paymentPlanUpper = paymentPlan.ToUpper();
            switch (paymentPlanUpper)
            {
                case "TRUE":
                case "I":
                    return "P";
                case "Q":
                case "H":
                case "S":
                    return null;
            }

            if (isInstall)
            {
                return "P";
            }

            return null;
        }

        private static string GetLegalDescription(string propertyType, string ownerInterest, string legal)
        {
            if (propertyType == "O")
            {
                return (ownerInterest + " " + legal).Trim();
            }

            return legal;
        }

        private static Tuple<string, bool> GetSubjurisdictionCodeAndIsBpp(int taxYear, string jurisdictionKey, DataloadFileFieldValue theirSubjurisdictionCode, AmountAndType amountToEmit, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            if (amountToEmit.FieldName == SouthwestDataDataColumn.FieldNames.LateFee)
            {
                if (taxYear < 2004)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("File has BPP taxes in tax year " + taxYear + " for account number " + recAccountNumber));
                }

                return new Tuple<string, bool>(mappingCode?.OurOtherCode, true);
            }

            var rtn = mappingCode?.OurCode;
            if (!(mappingCode is null) && string.IsNullOrEmpty(rtn))
            {
                return new Tuple<string, bool>(null, false);
            }

            switch (jurisdictionKey)
            {
                case "L030":
                case "L077AD":
                case "L102":
                case "L138AD":
                case "L195AD":
                case "L200":
                    if (mappingCode is null)
                    {
                        rtn = "000";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
                case "L102AD":
                case "L165AD":
                    if (mappingCode is null)
                    {
                        rtn = "CAD";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
            }

            return new Tuple<string, bool>(rtn, false);
        }

        private static string TestPropertyTypeCode(string propertyTypeCode, int lineNumber, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode, lineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode, lineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(string accountNumberPrefix, string jurisdictionKey, bool isPersonal, int lineNumber, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            switch (jurisdictionKey)
            {
                case "L030":
                case "L077AD":
                case "L102AD":
                case "L102":
                case "L165AD":
                case "L195AD":
                {
                    if (isPersonal)
                    {
                        return new Tuple<string, bool>("P", true);
                    }

                    var rtn = TestPropertyTypeCode(accountNumberPrefix, lineNumber, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                    if (rtn == "P")
                    {
                        return new Tuple<string, bool>(rtn, true);
                    }

                    if (!(rtn is null))
                    {
                        return new Tuple<string, bool>(rtn, false);
                    }

                    return new Tuple<string, bool>("R", false);
                }
                default:
                {
                    if (isPersonal)
                    {
                        return new Tuple<string, bool>("P", false);
                    }

                    var rtn = TestPropertyTypeCode(accountNumberPrefix, lineNumber, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                    return new Tuple<string, bool>(rtn, false);
                }
            }
        }

        private void FixAddressAndSetReturnIndicator(DataloadFileLine line,
            MapoutFileRecord rec,
            Notification notification,
            IReadOnlyDictionary<string, string> cityZipToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> cityToStateCodeLookup,
            IReadOnlyDictionary<string, HashSet<string>> zipToCityLookup,
            StringMatchGroup addressStringMatches,
            StringMatchGroup commentStringMatches,
            StringMatchGroup careOfStringMatches,
            StringMatchGroup businessStringMatches,
            StringMatchGroup undeliverableStringMatches,
            StringMatchGroup foreignAddressStringMatches)
        {
            // they sometimes shift the columns to the left when columns are empty
            var addressLines = new[]
            {
                line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerInCareOf).StringValue,
                line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerAddressLine1).StringValue,
                line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerAddressLine2).StringValue,
                line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerAddressLine3).StringValue,
            };
            var zipCode = new string(line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerZip).StringValue
                .Where(char.IsLetterOrDigit).ToArray());
            if (zipCode.EndsWith("USA"))
            {
                zipCode = zipCode.Substring(0, zipCode.Length - 3);
            }

            var zipPlus = "";
            if (zipCode.Length == 9)
            {
                zipPlus = zipCode.Substring(5);
                zipCode = zipCode.Substring(0, 5);
            }

            var city = line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerCity).StringValue;
            var state = line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerState).StringValue;
            var name1 = line.GetValue(SouthwestDataDataColumn.FieldNames.OwnerName).StringValue;
            rec.OriginalName1 = name1;

            var result = _mediator.Send(new StandardizeDataloadAddress.Request(
                name1,
                addressLines,
                city,
                state,
                zipCode,
                zipPlus,
                cityZipToStateCodeLookup,
                cityToStateCodeLookup,
                zipToCityLookup,
                addressStringMatches,
                commentStringMatches,
                careOfStringMatches,
                businessStringMatches,
                undeliverableStringMatches,
                foreignAddressStringMatches,
                line.LineNumber,
                notification)).Result;

            rec.Name1 = result.Name1;
            rec.Name2 = result.Name2;
            rec.MailingAddress = result.Address;
            rec.ReturnIndicator = result.IsReturn ? "Y" : "";
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            if (!(request.Write is null))
            {
                var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = null };
                try
                {
                    Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.MapYear9999To, request.Write, convertedClientFileInfo);
                }
                catch (Exception exception)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor(exception.Message));
                }

                return convertedClientFileInfo;
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outputFilePath };
                try
                {
                    Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.MapYear9999To, Write, convertedClientFileInfo);
                }
                catch (Exception exception)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor(exception.Message));
                }

                return convertedClientFileInfo;

                void Write(MapoutFileRecord item)
                {
                    MappingFileTools.Write(mapoutFileColumnsInOrder, writer, item);
                }
            }
        }

        public class AmountAndType
        {
            public AmountAndType(decimal amountDue, string fieldName)
            {
                AmountDue = amountDue;
                FieldName = fieldName;
            }

            public decimal AmountDue { get; }
            public string FieldName { get; }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ConvertedClientFileInfo>
        {
            public Request(
                string jurisdictionCode,
                string dataloadFileDate,
                string dataFilePath,
                string maxTaxYearWanted,
                string mapYear9999To,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                if (!(mapYear9999To is null) && int.TryParse(mapYear9999To, out var year))
                {
                    MapYear9999To = year;
                }

                Write = write;
            }

            public Request(
                string jurisdictionCode,
                string dataloadFileDate,
                string dataFilePath,
                string maxTaxYearWanted,
                int mapYear9999To,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                MapYear9999To = mapYear9999To;
                Write = write;
            }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DataFilePath { get; }
            public string MaxTaxYearWanted { get; }
            public int MapYear9999To { get; }
            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }
        }
    }
}