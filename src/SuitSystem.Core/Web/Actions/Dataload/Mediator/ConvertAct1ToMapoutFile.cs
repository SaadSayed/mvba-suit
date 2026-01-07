using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Extensions;

using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertAct1ToMapoutFile : RequestHandler<ConvertAct1ToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertAct1ToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string accountInfoFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
        {
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
            var files = _mediator.Send(new GetAct1DataloadFiles.Request(accountInfoFile)).Result;
            if (files.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No ACT1 files found. Add one then reload."));
                return convertedClientFileInfo;
            }

            var potentialTaxRecordFiles = files.Where(x => x.FileType == FileType.Act1TaxRecords).ToList();
            if (potentialTaxRecordFiles.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No matching ACT1 tax record files found for this file. Add one then reload."));
                return convertedClientFileInfo;
            }

            if (potentialTaxRecordFiles.Count != 1)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Multiple matching ACT1 tax record files found for this file. Remove others then reload."));
                return convertedClientFileInfo;
            }

            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var taxRecordFile = potentialTaxRecordFiles.First();

            var businessStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressBusinessStringMatches.Request()).Result);
            var addressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressStreetStringMatches.Request()).Result);
            var commentStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCommentStringMatches.Request()).Result);
            var careOfStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCareOfStringMatches.Request()).Result);
            var undeliverableStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result);
            var foreignAddressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressForeignAddressStringMatches.Request()).Result);

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionCode);
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode).ToHashSet();
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, ClientSharedFields.Act1);

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var checkedAccountLine = new HashSet<string>();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");
            {
                var toWrite = new List<MapoutFileRecord>();

                void WriteAndClearToWrite()
                {
                    MappingFileTools.Write(toWrite, maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                var accountLookup = _mediator.Send(new ReadLinesFromFile.Request(accountInfoFile)).Result
                    .Select(TryFixLineThatIsShortDueToMissingPropertyDescriptionField)
                    .Select((x, i) => new DataloadFileLine(x, i, Act1DataColumn.GetField))
                    .Select(x => new { Line = x, Account = x.GetValue(Act1DataColumn.FieldNames.AccountNumber).StringValue })
                    .GroupBy(x => x.Account)
                    .ToDictionary(x => x.Key, x => x.First().Line);

                var accountsSeen = new Dictionary<string, int>();
                foreach (var taxInfoLine in _mediator.Send(new ReadLinesFromFile.Request(taxRecordFile.FileName)).Result.Select((x, i) => new DataloadFileLine(x, i, Act1TaxRecordDataColumn.GetField)))
                {
//					if (taxInfoLine.LineNumber < 20371)
//					{
//						continue;
//					}
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var notification = Act1TaxRecordDataColumn.VerifyColumns(taxInfoLine);
                    if (!notification.IsValid)
                    {
                        if (notification.HasWarnings)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.WarningFor("On line " + taxInfoLine.LineNumber + ": " + notification.Warnings));
                        }
#if DEBUG
                        Console.Error.WriteLine("On line " + taxInfoLine.LineNumber + ": " + notification);
#endif
                        if (notification.HasErrors)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                            continue;
                        }
                    }

                    var accountNumber = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.AccountNumber).StringValue;
#if DEBUG
                    if (!accountLookup.ContainsKey(accountNumber))
                    {
                        continue;
                    }
#endif
                    var accountInfoLine = accountLookup[accountNumber];
                    if (checkedAccountLine.Add(accountNumber))
                    {
                        notification = Act1DataColumn.VerifyColumns(accountInfoLine);
                        if (!notification.IsValid)
                        {
                            if (notification.HasWarnings)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.WarningFor("Info for account " + accountNumber + ": " + notification.Warnings));
                            }
#if DEBUG
                            Console.Error.WriteLine("Info for account " + accountNumber + ": " + notification);
#endif
                            if (notification.HasErrors)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                                continue;
                            }
                        }
                    }

                    var rec = new MapoutFileRecord
                    {
                        Id = taxInfoLine.LineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionCode),
                        GeoNumber = accountInfoLine.GetValue(Act1DataColumn.FieldNames.TaxApprDistAcct).StringValue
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

                    DoPostProcessing(
                        taxInfoLine,
                        rec,
                        accountInfoLine,
                        convertedClientFileInfo,
                        subjurisdictionCodeMap,
                        propertyTypeCodeMap,
                        holdCodeMap,
                        jurisdiction,
                        subjurisdictionCache,
                        ignoredSubjurisdictionCodes);
                    FixAddressAndSetReturnIndicator(
                        accountInfoLine,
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

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        public static string TryFixLineThatIsShortDueToMissingPropertyDescriptionField(string input)
        {
            if (input.Length == 1064)
            {
                return input; // normal
            }

            // the specific problem we're trying to correct is the line is 40 characters short. 
            // the missing characters are due to one of the property description fields being empty instead of padded

            if (input.Length != 1024)
            {
                return input; // not the problem we're looking for
            }
            // this causes the AccountAcres (and all subsequent fields) to appear 40 characters to the left of where expected
            // so we look for digits in the shifted location of the AccountAcres field.

            const int cutPoint = 196;
            if (!input.Substring(cutPoint, 11).All(char.IsDigit))
            {
                return input; // not the problem we're looking for
            }

            var @fixed = input.Substring(0, cutPoint) + "".PadRight(40, ' ') + input.Substring(cutPoint);
            return @fixed;
        }

        private static void SetTaxAmounts(DataloadFileLine taxInfoLine, MapoutFileRecord rec)
        {
            rec.MaintenanceOperationsTax = 0;
            rec.InterestSinkingTax = 0;
            var levy = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.Levy).GetDecimalValue(2);
            var discountGranted = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.DiscountGranted).GetDecimalValue(2);
            var levyPaid = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.LevyPaid).GetDecimalValue(2);
            var baseTax = 0m;
            if (levy >= 0)
            {
                baseTax = levy - discountGranted - levyPaid; // bugz: 101704
            }

            rec.BaseTax = baseTax;
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static void DoPostProcessing(DataloadFileLine taxInfoLine,
            MapoutFileRecord rec,
            DataloadFileLine accountInfoLine,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup holdCodeMap,
            Domain.Jurisdiction jurisdiction,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes)
        {
            var jurisdictionKey = rec.JurisdictionCode;
            var taxYear = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.TaxYear);
            rec.TaxYear = taxYear.StringValue;
            SetTaxAmounts(taxInfoLine, rec);
            {
                // scope local variables
                var theirSubjurisdictionCode = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(jurisdictionKey, theirSubjurisdictionCode, rec.AccountNumber, convertedClientFileInfo, subjurisdictionCodeMap);
                if (rec.SubjurisdictionCode is null || rec.SubjurisdictionCode == "X")
                {
                    return; // not a client, or is a new code
                }
            }
            {
                // scope local variables
                var deferralStart = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerDeferralStart).StringValue;
                var deferralEnd = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerDeferralEnd).StringValue;
                var hspaStart = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.HsPaBeginDate).StringValue;
                var billSuppr = accountInfoLine.GetValue(Act1DataColumn.FieldNames.BillSuppr);
                rec.HoldIndicator = GetHoldIndicator(deferralStart, deferralEnd, hspaStart, billSuppr, convertedClientFileInfo, holdCodeMap, rec.AccountNumber);
                var omitFlag = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.OmitFlag).StringValue;
                // ReSharper disable once StringLiteralTypo
                rec.Comment = ((billSuppr.Length > 0 ? "Bill-Suppr=" + billSuppr : "") + " " + (omitFlag.Length > 0 ? "Omit-Flag=" + omitFlag : "")).Trim();
                var splitPayFlag = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.SplitPayFlag).StringValue;
                rec.PaidIndicator = GetPaidIndicator(splitPayFlag, billSuppr);
                var bankruptcyFlag = accountInfoLine.GetValue(Act1DataColumn.FieldNames.BankruptcyFlag).StringValue;
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(bankruptcyFlag, billSuppr);
                var rollCode = accountInfoLine.GetValue(Act1DataColumn.FieldNames.RollCode);
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(rollCode, jurisdictionKey, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
                rec.PropertyType = propertyType;
                if (!(rec.SubjurisdictionCode is null) && rec.SubjurisdictionCode != "X")
                {
                    if (!subjurisdictionCache.ContainsKey(Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode)))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Subjurisdiction " + rec.SubjurisdictionCode + " was used for account " + rec.AccountNumber + " due to a converter rule - that subjurisdiction needs to be created."));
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
            }
            {
                // scope local variables
                var delinquencyDate = taxInfoLine.GetValue(Act1TaxRecordDataColumn.FieldNames.DueDate).GetDate();
                var riResult = GetRollbackIndicator(taxYear.GetIntValue(), delinquencyDate);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            {
                var desc1 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.LegalLine1);
                var desc2 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.LegalLine2);
                var desc3 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.LegalLine3);
                var desc4 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.LegalLine4);
                var desc5 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.LegalLine5);
                var acres = accountInfoLine.GetValue(Act1DataColumn.FieldNames.AccountAcres);
                rec.LegalInfo = new LegalInfo
                {
                    Acres = acres.GetDecimalValue(4)
                };
                var acresText = rec.LegalInfo.Acres.Value.ToString();
                rec.LegalDescription = ((((desc1 + " " + desc2).Trim() + " " + desc3).Trim() + " " + desc4).Trim() + " " + desc5).Trim();
                if (!rec.LegalDescription.Contains("ACRES " + acresText) && !rec.LegalDescription.Contains("ACRES " + acresText.TrimStart('0')))
                {
                    rec.LegalDescription = (rec.LegalDescription + " " + acresText + " AC").Trim();
                }
            }
        }

        private void FixAddressAndSetReturnIndicator(
            DataloadFileLine accountInfoLine,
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
            var addressLines = new[]
            {
                accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerLine2).StringValue,
                accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerLine3).StringValue,
                accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerLine4).StringValue,
            };
            var untrimmedValue = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerZipCode, false).StringValue.Replace("\x00", "0");
            var zipCode = untrimmedValue.Substring(0, 5).Trim();
            var zipPlus = untrimmedValue.Substring(6, 4).Trim();
            var city = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerCity).StringValue.Replace("\x00", "").Trim();
            var state = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerState).StringValue;
            var name1 = accountInfoLine.GetValue(Act1DataColumn.FieldNames.OwnerLine1).StringValue;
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
                accountInfoLine.LineNumber,
                notification)).Result;

            rec.Name1 = result.Name1;
            rec.Name2 = result.Name2;
            rec.MailingAddress = result.Address;
            rec.ReturnIndicator = result.IsReturn ? "Y" : null;
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        [CanBeNull]
        private static string GetBankruptcyCode(string bankruptcyFlag, DataloadFileFieldValue billSuppr)
        {
            if (bankruptcyFlag == "B") // true
            {
                return "BANKRUPT";
            }

            if (billSuppr.Length > 0)
            {
                var a = billSuppr.Substring(0, 1);
                if (a == "B")
                {
                    return "BANKRUPT";
                }

                if (billSuppr.Length > 1)
                {
                    a = billSuppr.Substring(1, 1);
                    if (a == "B")
                    {
                        return "BANKRUPT";
                    }
                }
            }

            return null;
        }

        [CanBeNull]
        private static string GetPaidIndicator(string splitPayFlag, DataloadFileFieldValue billSuppr)
        {
            if (splitPayFlag.Length > 0)
            {
                if (splitPayFlag == "Q")
                {
                    return "Q";
                }

                if (splitPayFlag == "H")
                {
                    return "H";
                }

                if (splitPayFlag != "D")
                {
                    return "";
                }
            }

            if (billSuppr.Length == 0)
            {
                return null;
            }

            var a = billSuppr.Substring(0, 1);
            if (a == "Q")
            {
                return "Q";
            }

            if (billSuppr.Length < 2)
            {
                return null;
            }

            var b = billSuppr.Substring(1, 1);
            if (b == "Q")
            {
                return "Q";
            }

            return null;
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var setLaw3311Flag = false;
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (jurisdictionKey == "L092S3")
            {
                if (rtn == "P")
                {
                    setLaw3311Flag = true;
                }
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        [CanBeNull]
        private static string GetSubjurisdictionCode(string jurisdictionKey, DataloadFileFieldValue theirSubjurisdictionCode, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, accountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (rtn is null)
            {
                return null;
            }

            switch (jurisdictionKey)
            {
                case "L161C2":
                    if (rtn == "CED")
                    {
                        switch (accountNumber.Substring(0, 2))
                        {
                            case "14":
                            case "20":
                            case "26":
                            case "28":
                            case "34":
                            case "48":
                                return rtn;
                            default:
                                return null; // school districts that we don't collect
                        }
                    }

                    break;
            }

            return rtn;
        }

        [NotNull]
        private static RollbackPair GetRollbackIndicator(int taxYear, DateTime delinquencyDate)
        {
            var expectedDelinquencyDate = DateTimeExtensions.GetDelinquencyDate(taxYear);
            if (delinquencyDate > expectedDelinquencyDate)
            {
                return new RollbackPair("S", delinquencyDate.ToString("yyyyMMdd"));
            }

            return new RollbackPair(null, null);
        }

        [CanBeNull]
        private static string GetHoldIndicator(string deferralStart, string deferralEnd, string hspaStart, DataloadFileFieldValue billSuppr, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber)
        {
            if (deferralStart.Length > 0 && deferralStart != GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
            {
                if (deferralEnd.Length > 0 && deferralEnd == GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
                {
                    return "O";
                }
            }

            if (hspaStart.Length > 0 && hspaStart != GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
            {
                return "R";
            }

            if (billSuppr.Length == 0)
            {
                return null;
            }

            var mappingCode = holdCodeMap.TryGetMatch(billSuppr.StringValue, billSuppr.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(billSuppr.StringValue, billSuppr.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            if (!(request.Write is null))
            {
                return Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.Write);
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var result = Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, Write, outputFilePath);
                return result;

                void Write(MapoutFileRecord item)
                {
                    MappingFileTools.Write(mapoutFileColumnsInOrder, writer, item);
                }
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ConvertedClientFileInfo>
        {
            public Request(
                string jurisdictionCode,
                string dataloadFileDate,
                string dataFilePath,
                string maxTaxYearWanted,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                Write = write;
            }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DataFilePath { get; }
            public string MaxTaxYearWanted { get; }
            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }
        }
    }
}