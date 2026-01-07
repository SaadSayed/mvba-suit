using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Extensions;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ConvertTheSoftwareGroupToMapoutFile : RequestHandler<ConvertTheSoftwareGroupToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertTheSoftwareGroupToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string dataFile, string maxTaxYearWanted, string splitAccountsFilePath, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.TryGetJurisdiction(jurisdictionCode);
            if (jurisdiction is null)
            {
                var clientFileInfo = new ConvertedClientFileInfo();
                clientFileInfo.Notification.Add(Notification.ErrorFor("Please select a Jurisdiction"));
                return clientFileInfo;
            }
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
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
            var clientSoftwareType = ClientSharedFields.TheSoftwareGroup;
            var commentCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CommentMappingCode, clientSoftwareType);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSoftwareType);
            var bankruptcyCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.BankruptcyMappingCode, clientSoftwareType);
            var causeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.SuitCauseMappingCode, clientSoftwareType);
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSoftwareType);
            var sharedFieldCodeMap = new DataloadMappingCodeGroup(clientSoftwareType.CodeTypesThatComeFromTheSameClientField
                .Select(x => x.GetDataMappingCodes(jurisdictionDataloadMappingCodes))
                .SelectMany(x => x)
                .ToList());

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);
            var texasCitiesStringMatches = new StringMatchGroup(cityStateZipsList.Where(x => x.State == "TX").Select(x => new StringMatch { Text = x.City, MatchType = StringMatchType.EndsWith }));

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");

            var splitAccountCorrectionsLookup = _mediator.Send(new LoadTheSoftwareGroupSplitAccountsFile.Request(splitAccountsFilePath)).Result;
            var splitAccountsFromRavenLookup = _mediator.Send(new GetSplitAccountsForTheSoftwareGroupFromRaven.Request(jurisdictionCode)).Result
                .GroupBy(x => x.TheirAccountNumber)
                .ToDictionary(x => x.Key, x => x.ToList());

            {
                var toWrite = new List<MapoutFileRecord>();

                void WriteAndClearToWrite()
                {
                    if (toWrite.Count == 0)
                    {
                        return;
                    }

                    if (splitAccountCorrectionsLookup.Count > 0)
                    {
                        TryAddSuffixToAccountNumber(toWrite, splitAccountCorrectionsLookup);
                    }

                    var groupedByModifiedAccountNumber = toWrite.GroupBy(x => x.AccountNumber).ToList();
                    var groupedByOwner = toWrite.GroupBy(x => x.OriginalName1).ToList();
                    var accountNumber = toWrite.First().AccountNumber;
                    if (groupedByModifiedAccountNumber.Count == 1 && groupedByOwner.Count > 1)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account " + accountNumber + " has multiple owners: " + groupedByOwner.Select(x => x.Key).ToArray().CombineAsEnglishSentence() + ". Download the split accounts file and provide unique suffixes for each."));
                    }

                    // ReSharper disable once AssignNullToNotNullAttribute
                    if (splitAccountsFromRavenLookup.ContainsKey(accountNumber))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account " + accountNumber + " in the file will not be mapped correctly to the existing account. Download the split accounts file to check/provide the correct suffix."));
                    }

                    MappingFileTools.Write(Group(toWrite).ToList(), maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                var firstLine = GetFirstTaxRecordLine(dataFile);
                var subType = TheSoftwareGroupDataColumn.GetSubType(firstLine);
                if (subType == TheSoftwareGroupDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (column positions have changed)."));
                    return convertedClientFileInfo;
                }

                var recordTypes = TheSoftwareGroupRecordType.GetAll().ToList();
                var badLines = new List<DataloadFileLine>();

                void CheckForBadLine(DataloadFileLine line)
                {
                    if (recordTypes.Any(x => x.IsMatch(line.OriginalString, line.LineNumber)))
                    {
                        return;
                    }

                    badLines.Add(line);
                }

                var numTaxRecordsRead = 0;
                var numTaxRecordsWhereBaseTaxIsGreaterThanOriginalTax = 0;

                void CollectCalculationTypeStat(DataloadFileLine line)
                {
                    numTaxRecordsRead++;
                    var taxDueMo = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueMO).GetDecimalValue(2);
                    var taxDueIs = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueIS).GetDecimalValue(2);
                    var taxMo = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxMO).GetDecimalValue(2);
                    var taxIs = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxIS).GetDecimalValue(2);
                    var originalTax = taxMo + taxIs;
                    var baseTax = taxDueMo + taxDueIs;
                    if (baseTax > originalTax)
                    {
                        numTaxRecordsWhereBaseTaxIsGreaterThanOriginalTax++;
                    }
                }

                decimal? percentBaseTaxGreaterThanOriginalTax = null;
                var adjustTaxAmounts = false;
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

                var accountsSeen = new Dictionary<string, MapoutFileRecord>();
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(dataFile, EncodingExtensions.UTF8EncodingWithoutByteOrderMarker)).Result
                             .Select((x, i) => new DataloadFileLine(x, i, y => TheSoftwareGroupDataColumn.GetField(subType, y)))
                             .ForEach(CheckForBadLine)
                             .Where(x => TheSoftwareGroupRecordType.TaxRecord.IsMatch(x.OriginalString, 0))
                             .ForEach(CollectCalculationTypeStat)
                             .OrderBy(line => line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue.EmptyToNull() ?? line.GetValue(TheSoftwareGroupDataColumn.FieldNames.GeoNumber).StringValue))
                {
//					if (line.LineNumber < 20380)
//					{
//						continue;
//					}

                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    if (percentBaseTaxGreaterThanOriginalTax is null)
                    {
                        percentBaseTaxGreaterThanOriginalTax = 100m * numTaxRecordsWhereBaseTaxIsGreaterThanOriginalTax / (numTaxRecordsRead == 0 ? 1 : numTaxRecordsRead);
                        adjustTaxAmounts = percentBaseTaxGreaterThanOriginalTax > 5;
                    }

                    var notification = TheSoftwareGroupDataColumn.VerifyColumns(subType, line);
                    if (!notification.IsValid)
                    {
                        if (notification.HasWarnings)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.WarningFor("On line " + line.LineNumber + ": " + notification.Warnings));
                        }
// #if DEBUG
//                         Console.Error.WriteLine("On line " + line.LineNumber + ": " + notification);
// #endif
                        if (notification.HasErrors)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                            continue;
                        }
                    }

                    var rawAccountNumber = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue;
                    var rawGeoNumber = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.GeoNumber).StringValue;
                    var rec = new MapoutFileRecord
                    {
                        Id = line.LineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(rawAccountNumber.Length > 0 ? rawAccountNumber : rawGeoNumber, jurisdictionCode),
                        GeoNumber = rawGeoNumber.Length > 0 ? rawGeoNumber : rawAccountNumber,
                        MaintenanceOperationsTax = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueMO).GetDecimalValue(2),
                        InterestSinkingTax = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueIS).GetDecimalValue(2),
                        TaxYear = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxYear).StringValue
                    };

                    if (!accountsSeen.ContainsKey(rec.AccountNumber))
                    {
                        WriteAndClearToWrite();
                        toWrite.Add(rec);
                        rec.TaxRollKey = (10 * (1 + accountsSeen.Count)).ToString().PadLeft(6, '0');
                        accountsSeen.Add(rec.AccountNumber, rec);
                    }
                    else
                    {
                        toWrite.Add(rec);
                    }

                    rec.TaxRollKey = accountsSeen[rec.AccountNumber].TaxRollKey;
                    rec.FileDate = sLastUpdate;

                    DoPostProcessing(
                        line,
                        rec,
                        convertedClientFileInfo,
                        subjurisdictionCodeMap,
                        commentCodeMap,
                        holdCodeMap,
                        propertyTypeCodeMap,
                        bankruptcyCodeMap,
                        causeCodeMap,
                        paidIndicatorCodeMap,
                        sharedFieldCodeMap,
                        subjurisdictionCache,
                        ignoredSubjurisdictionCodes,
                        adjustTaxAmounts,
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
                        foreignAddressStringMatches,
                        texasCitiesStringMatches);
                }

                WriteAndClearToWrite();
                convertedClientFileInfo.AdjustedTaxAmounts = adjustTaxAmounts;
                convertedClientFileInfo.PercentBaseTaxGreaterThanOriginalTax = percentBaseTaxGreaterThanOriginalTax ?? 0;

                if (badLines.Any())
                {
                    convertedClientFileInfo.Notification.Add(Notification.InfoFor("Ignored the following lines as they do not match one of the expected patterns: " + badLines.Select(x => x.LineNumber.ToString()).ToArray().CombineAsEnglishSentence()));
                }
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        private static void TryAddSuffixToAccountNumber(IReadOnlyCollection<MapoutFileRecord> toWrite, IReadOnlyDictionary<string, List<TheSoftwareGroupSplitAccountInfo>> splitAccountsLookup)
        {
            var firstRecord = toWrite.First();
            var accountNumber = firstRecord.AccountNumber;
            if (string.IsNullOrEmpty(accountNumber) || !splitAccountsLookup.TryGetValue(accountNumber, out var accountList))
            {
                return;
            }

            // toWrite may contain tax records for different owners => split
            var toWriteGroupedByOwnerName = toWrite
                .GroupBy(x => x.OriginalName1)
                .ToDictionary(x => x.Key, x => x.ToList());

            foreach (var ownerName in toWriteGroupedByOwnerName.Keys)
            {
                var match = accountList.FirstOrDefault(x => x.Name == ownerName);

                if (match?.OurSuffix is null)
                {
                    continue;
                }

                var suffix = match.OurSuffix.Trim();
                var mapoutFileRecords = toWriteGroupedByOwnerName[ownerName];
                foreach (var record in mapoutFileRecords)
                {
                    record.AccountNumber += suffix;
                }
            }
        }

        public static string GetFirstTaxRecordLine(string filePath)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();

            var lineNumber = 0;
            foreach (var line in mediator.Send(new ReadLinesFromFile.Request(filePath)).Result)
            {
                if (TheSoftwareGroupRecordType.TaxRecord.IsMatch(line, lineNumber))
                {
                    return line;
                }

                lineNumber++;
            }

            return "";
        }

        private static IEnumerable<MapoutFileRecord> Group(ICollection<MapoutFileRecord> toWrite)
        {
            if (toWrite.Count == 0)
            {
                yield break;
            }

            var jurisdictionCode = toWrite.First().JurisdictionCode;
            switch (jurisdictionCode)
            {
                case "L121":
                case "L147AD":
                case "L147C2":
                case "L147S1":
                    var items = toWrite.GroupBy(x => new { x.SubjurisdictionCode, x.TaxYear, x.AccountNumber }).ToList();
                    foreach (var itemSet in items)
                    {
                        var toReturn = itemSet.First();
                        foreach (var item in itemSet.Skip(1))
                        {
                            toReturn.BaseTax += item.BaseTax;
                            toReturn.InterestSinkingTax += item.InterestSinkingTax;
                            toReturn.MaintenanceOperationsTax += item.MaintenanceOperationsTax;
                            toReturn.OriginalTax += item.OriginalTax;
                        }

                        yield return toReturn;
                    }

                    break;
                default:
                    foreach (var item in toWrite)
                    {
                        yield return item;
                    }

                    yield break;
            }
        }

        private static void SetTaxAmounts(DataloadFileLine line, MapoutFileRecord rec, bool adjustTaxAmounts)
        {
            var taxDueMo = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueMO).GetDecimalValue(2);
            var taxDueIs = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxDueIS).GetDecimalValue(2);
            var taxMo = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxMO).GetDecimalValue(2);
            var taxIs = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.TaxIS).GetDecimalValue(2);
            rec.OriginalTax = taxMo + taxIs;
            rec.BaseTax = taxDueMo + taxDueIs;

            if (adjustTaxAmounts)
            {
                var paidAmt = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.PaidAmount).GetDecimalValue(2);
                var discount = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Discount).GetDecimalValue(2);
                var adjMo = 0m;
                var adjIs = 0m;
                if (taxDueMo > 0)
                {
                    adjMo = taxMo - paidAmt - discount;
                }
                else if (taxDueIs > 0)
                {
                    adjIs = taxIs - paidAmt - discount;
                }

                rec.OriginalTax = taxMo + taxIs;
                rec.MaintenanceOperationsTax = adjMo;
                rec.InterestSinkingTax = adjIs;
                rec.BaseTax = adjMo + adjIs;
            }
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.BankruptcyMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.CommentMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.CauseMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static void DoPostProcessing(DataloadFileLine line,
            MapoutFileRecord rec,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup commentCodeMap,
            DataloadMappingCodeGroup holdCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup bankruptcyCodeMap,
            DataloadMappingCodeGroup causeCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            DataloadMappingCodeGroup sharedFieldCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            bool adjustTaxAmounts,
            Jurisdiction jurisdiction)
        {
            var jurisdictionKey = rec.JurisdictionCode;
            SetTaxAmounts(line, rec, adjustTaxAmounts);
            var taxYear = rec.TaxYear;
            {
                // scope local variables
                var theirSubjurisdictionCode = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(jurisdictionKey, theirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                var misc = new[]
                    {
                        line.GetValue(TheSoftwareGroupDataColumn.FieldNames.MiscCode),
                        line.GetValue(TheSoftwareGroupDataColumn.FieldNames.MiscCode2),
                        line.GetValue(TheSoftwareGroupDataColumn.FieldNames.MiscCode3),
                        line.GetValue(TheSoftwareGroupDataColumn.FieldNames.MiscCode4),
                        line.GetValue(TheSoftwareGroupDataColumn.FieldNames.MiscCode5),
                    }
                    .Where(x => x.Length > 0)
                    .ToArray();
                var codesThatMatchAny = GetCodesInSharedFieldThatMatchAnyRule(misc, sharedFieldCodeMap);

                var rawAccountNumber = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber, false).StringValue; // could be blank
                var propertyTypeCode = rawAccountNumber.Substring(0, 1);

                rec.HoldIndicator = GetHoldIndicator(propertyTypeCode, misc, jurisdictionKey, convertedClientFileInfo, holdCodeMap, rec.AccountNumber, codesThatMatchAny);
                var receipt = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Receipt).StringValue;
                rec.Comment = GetComment(receipt, misc, jurisdictionKey, theirSubjurisdictionCode, convertedClientFileInfo, commentCodeMap, rec.AccountNumber, codesThatMatchAny);
                var halfPay = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.HalfPay).StringValue;
                rec.PaidIndicator = GetPaidIndicator(halfPay, misc, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber, codesThatMatchAny);
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : GetCause(misc, convertedClientFileInfo, causeCodeMap, rec.AccountNumber, codesThatMatchAny);
                var legalActionCode = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.LegalActionCode).StringValue;
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(misc, jurisdictionKey, legalActionCode, convertedClientFileInfo, bankruptcyCodeMap, rec.AccountNumber, codesThatMatchAny);
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(propertyTypeCode, misc, jurisdictionKey, line.LineNumber, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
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
                var riResult = GetRollbackIndicator(taxYear, jurisdictionKey, rec.SubjurisdictionCode);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            {
                var desc1 = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Description1).StringValue.Replace("||||", " ");
                var desc2 = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Description2).StringValue.Replace("||||", " ");
                var desc3 = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Description3).StringValue.Replace("||||", " ");
                rec.LegalDescription = ((desc1 + " " + desc2).Trim() + " " + desc3).Replace("|", "").Trim();
                if (jurisdictionKey == "L121")
                {
                    rec.LegalDescription = "Account# " + line.GetValue(TheSoftwareGroupDataColumn.FieldNames.GeoNumber) + " ; " + rec.LegalDescription;
                }
            }
        }

        private static HashSet<string> GetCodesInSharedFieldThatMatchAnyRule(IEnumerable<DataloadFileFieldValue> codes, DataloadMappingCodeGroup sharedFieldCodeMap)
        {
            var result = codes.Select(x => x.StringValue).Where(sharedFieldCodeMap.MatchesAnyRule).ToHashSet();
            return result;
        }

        private static string GetCause(IEnumerable<DataloadFileFieldValue> misc, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup causeCodeMap, string recAccountNumber, ICollection<string> codesThatMatchAny)
        {
            var codes = new List<string>();
            foreach (var code in misc)
            {
                var mappingCode = causeCodeMap.TryGetMatch(code.StringValue, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SuitCauseMappingCode);
                if (mappingCode is null && !codesThatMatchAny.Contains(code.StringValue) && causeCodeMap.IsSharedField)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.SuitCauseMappingCode));
                    continue;
                }

                codes.Add(mappingCode?.OurCode);
            }

            return codes.FirstOrDefault(rtn => !(rtn is null));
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
            StringMatchGroup foreignAddressStringMatches,
            StringMatchGroup texasCities)
        {
            var situsString = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.SitusAddress).StringValue;
            if (situsString.Length > 0)
            {
                rec.SitusAddress = _mediator.Send(new ParseSitusAddress.Request(situsString, texasCities)).Result;
            }

            var addressLines = new[]
            {
                line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Address1).StringValue,
                line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Address2).StringValue,
                line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Address3).StringValue,
            };
            var untrimmedValue = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Zip, false).StringValue.Replace("\x00", "0");
            var zipCode = untrimmedValue.Substring(0, 5).Trim();
            var zipPlus = untrimmedValue.Substring(6, 4).Trim();
            var city = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.City).StringValue.Replace("\x00", "").Trim();
            var state = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.State).StringValue;
            var name1 = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Name).StringValue;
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
            rec.ReturnIndicator = result.IsReturn ? "Y" : GetReturnIndicator(line);
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        private static string GetBankruptcyCode(IEnumerable<DataloadFileFieldValue> misc, string jurisdictionKey, string legalActionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup bankruptcyCodeMap, string recAccountNumber, ICollection<string> codesThatMatchAny)
        {
            var codes = new List<string>();
            foreach (var code in misc)
            {
                var mappingCode = bankruptcyCodeMap.TryGetMatch(code.StringValue, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.BankruptcyMappingCode);
                if (mappingCode is null && !codesThatMatchAny.Contains(code.StringValue) && bankruptcyCodeMap.IsSharedField)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.BankruptcyMappingCode));
                    continue;
                }

                var rtn = mappingCode?.OurCode;
                codes.Add(rtn);
            }

            var bankruptcyCode = codes.FirstOrDefault(rtn => !(rtn is null));
            if (bankruptcyCode is null && legalActionCode.Length > 0)
            {
                switch (jurisdictionKey)
                {
                    case "L121":
                    case "L147AD":
                    case "L147C2":
                    case "L147S1":
                        if (legalActionCode.Contains("B"))
                        {
                            bankruptcyCode = "BANKRUPTCY";
                        }

                        break;
                }
            }

            return bankruptcyCode;
        }

        [CanBeNull]
        private static string GetPaidIndicator(string halfPay, DataloadFileFieldValue[] misc, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber, ICollection<string> codesThatMatchAny)
        {
            // ReSharper disable once StringLiteralTypo
            if (halfPay.Length > 0 && misc.Any(x => x.StringValue == "SPMT"))
            {
                return "H";
            }

            var codes = new List<DataloadMappingCode>();
            foreach (var code in misc)
            {
                var mappingCode = paidIndicatorCodeMap.TryGetMatch(code.StringValue, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
                if (mappingCode is null && !codesThatMatchAny.Contains(code.StringValue) && paidIndicatorCodeMap.IsSharedField)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
                    continue;
                }

                codes.Add(mappingCode);
            }

            var match = codes.FirstOrDefault(x => !(x is null));
            if (!(match is null))
            {
                var rtn = match.OurCode;
                return rtn;
            }

            if (halfPay.Length > 0)
            {
                return "H";
            }

            return null;
        }

        [SuppressMessage("ReSharper", "IdentifierTypo")]
        private static string GetComment(string receipt, IEnumerable<DataloadFileFieldValue> misc, string jurisdictionKey, DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup commentCodeMap, string recAccountNumber, ICollection<string> codesThatMatchAny)
        {
            var codes = new List<string>();
            foreach (var code in misc)
            {
                var mappingCode = commentCodeMap.TryGetMatch(code.StringValue, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CommentMappingCode);
                if (mappingCode is null && !codesThatMatchAny.Contains(code.StringValue) && commentCodeMap.IsSharedField)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.CommentMappingCode));
                    continue;
                }

                codes.Add(mappingCode?.OurCode);
            }

            var rtn = codes
                .Where(x => !string.IsNullOrEmpty(x))
                .Join(", ");

            var rtnb = "";
            switch (jurisdictionKey)
            {
                case "L011":
                    switch (theirSubjurisdictionCode.StringValue)
                    {
                        case "C01T":
                        case "S01T":
                        // ReSharper disable once StringLiteralTypo
                        case "TESDT":
                            rtnb = "Travis County";
                            break;
                        case "S01L":
                            rtnb = "Lee County";
                            break;
                        case "S03F":
                            // ReSharper disable once StringLiteralTypo
                            rtnb = "Fayette County";
                            break;
                    }

                    break;
                case "L105":
                    if (receipt.StartsWith("RB"))
                    {
                        rtnb = "ROLLBACK";
                    }
                    else
                    {
                        switch (theirSubjurisdictionCode.StringValue)
                        {
                            case "SHA-T":
                            case "SDS-T":
                                rtnb = "Travis County";
                                break;
                            case "SSM-C":
                            case "CSM-C":
                            case "SHA-C":
                                rtnb = "Caldwell County";
                                break;
                            case "SSM-G":
                            case "CSM-G":
                                rtnb = "Guadalupe County";
                                break;
                            case "SWI-C":
                                // ReSharper disable once StringLiteralTypo
                                rtnb = "Comal County";
                                break;
                        }
                    }

                    break;
                case "L163":
                    switch (theirSubjurisdictionCode.StringValue)
                    {
                        // ReSharper disable StringLiteralTypo
                        case "SDEFR":
                        case "SHOFR":
                            rtnb = "Frio County";
                            break;
                        case "SMVBE":
                            rtnb = "Bexar County";
                            break;
                        // ReSharper restore StringLiteralTypo
                    }

                    break;
            }

            if (rtnb.Length > 0)
            {
                if (rtn.Length > 0)
                {
                    rtn = rtn + ", " + rtnb;
                }
                else
                {
                    rtn = rtnb;
                }
            }

            return rtn;
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(string propertyTypeCode, IEnumerable<DataloadFileFieldValue> misc, string jurisdictionKey, int lineNumber, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            if (propertyTypeCode.Length > 1)
            {
                var propertyTypeStr = propertyTypeCode.Substring(0, 1) + propertyTypeCode.Substring(1).TrimEnd();
                if (propertyTypeStr.Trim().Length == 0)
                {
                    // just mark it as unknown type per Cindy
                    return new Tuple<string, bool>("X", false);
                }
            }

            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode, lineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode, lineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            var setLaw3311Flag = false;
            switch (jurisdictionKey)
            {
                case "L163":
                    if (rtn == "P")
                    {
                        setLaw3311Flag = true;
                    }

                    break;
                case "L246":
                    setLaw3311Flag = rtn == "P" || misc.Any(x => x.StringValue == "3311A" || x.StringValue == "April");
                    break;
            }

            if (rtn is null)
            {
                rtn = "X";
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        private static string GetSubjurisdictionCode(string jurisdictionKey, DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;

            if (rtn is null)
            {
                switch (jurisdictionKey)
                {
                    case "L001":
                    case "L011":
                    case "L094":
                    case "L105":
                    case "L163":
                    case "L246":
                        rtn = "000";
                        break;
                    case "L093AD":
                        rtn = "904";
                        break;
                }
            }

            return rtn;
        }

        private static RollbackPair GetRollbackIndicator(string taxYear, string jurisdictionKey, string subjurisdictionCode)
        {
            var indicator = "";
            switch (jurisdictionKey)
            {
                case "L094":
                    if (taxYear == "1985" || taxYear == "1988")
                    {
                        indicator = "T";
                    }

                    break;
            }

            var rollbackDate = GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate;
            switch (jurisdictionKey)
            {
                case "L094":
                    switch (subjurisdictionCode)
                    {
                        case "000":
                            if (taxYear == "1985")
                            {
                                rollbackDate = "19870201";
                            }
                            else if (taxYear == "1988")
                            {
                                rollbackDate = "19890301";
                            }

                            break;
                    }

                    break;
            }

            return new RollbackPair(indicator, rollbackDate);
        }

        private static string GetHoldIndicator(string propertyTypeCode, IEnumerable<DataloadFileFieldValue> misc, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber, ICollection<string> codesThatMatchAny)
        {
            switch (jurisdictionKey)
            {
                case "L011":
                case "L094":
                    if (propertyTypeCode == "C")
                    {
                        return "Y";
                    }

                    break;
            }

            var codes = new List<string>();

            foreach (var code in misc.Where(x => x.Length > 1))
            {
                var value = code.StringValue;
                if (jurisdictionKey == "L047" || jurisdictionKey == "L166")
                {
                    value = code.Length > 2 ? code.Substring(1, 1) : "";
                }

                if (value.Length == 0)
                {
                    continue;
                }

                var mappingCode = holdCodeMap.TryGetMatch(value, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
                if (mappingCode is null && !codesThatMatchAny.Contains(value) && holdCodeMap.IsSharedField)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
                    continue;
                }

                codes.Add(mappingCode?.OurCode);
            }

            var rtn = codes.FirstOrDefault(x => !(x is null));

            return rtn;
        }

        private static string GetReturnIndicator(DataloadFileLine line)
        {
            var undeliverableFlag = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.UndeliverableFlag);
            if (undeliverableFlag.StringValue.StartsWith("Y"))
            {
                return "Y";
            }

            return "";
        }

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            if (!(request.Write is null))
            {
                return Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.SplitAccountsFilePath, request.Write);
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var result = Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.SplitAccountsFilePath, Write, outputFilePath);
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
            public Request(string jurisdictionCode,
                string dataloadFileDate,
                string dataFilePath,
                string maxTaxYearWanted,
                string splitAccountsFilePath = null,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                SplitAccountsFilePath = splitAccountsFilePath;
                Write = write;
            }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DataFilePath { get; }
            public string MaxTaxYearWanted { get; }
            public string SplitAccountsFilePath { get; }
            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }
        }
    }
}