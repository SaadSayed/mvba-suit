using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertTrueAutomationToMapoutFile : RequestHandler<ConvertTrueAutomationToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertTrueAutomationToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string dataFile, [CanBeNull] string secondaryFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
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
            var clientSoftwareType = ClientSharedFields.TrueAutomation;
            var commentCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CommentMappingCode, clientSoftwareType);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSoftwareType);
            var bankruptcyCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.BankruptcyMappingCode, clientSoftwareType);
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSoftwareType);
            var cancelIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CancelIndicatorMappingCode, clientSoftwareType);
            var causeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.SuitCauseMappingCode, clientSoftwareType);
            var sharedFieldCodeMap = new DataloadMappingCodeGroup(clientSoftwareType.CodeTypesThatComeFromTheSameClientField
                .Select(x => x.GetDataMappingCodes(jurisdictionDataloadMappingCodes))
                .SelectMany(x => x)
                .ToList());

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            {
                var toWrite = new List<MapoutFileRecord>();

                void WriteAndClearToWrite()
                {
                    MappingFileTools.Write(toWrite, maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                var accountsSeen = new Dictionary<string, int>();
                foreach (var line in ReadLines(dataFile, secondaryFile)
                             .OrderBy(x => x.GetValue(TrueAutomationDataColumn.FieldNames.AccountNumber).StringValue))
                {
//					if (lineNumber < 26436)
//					{
//						continue;
//					}
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var accountNumber = line.GetValue(TrueAutomationDataColumn.FieldNames.AccountNumber).StringValue;
                    if (accountNumber == "0000000000-1")
                    {
                        convertedClientFileInfo.Notification.Add(Notification.WarningFor("Invalid account number on line " + line.LineNumber + ": " + accountNumber));
                        continue;
                    }

                    var notification = TrueAutomationDataColumn.VerifyColumns(line);
                    if (!notification.IsValid)
                    {
                        if (notification.HasWarnings)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.WarningFor("On line " + line.LineNumber + ": " + notification.Warnings));
                        }
#if DEBUG
                        Console.Error.WriteLine("On line " + line.LineNumber + ": " + notification);
#endif
                        if (notification.HasErrors)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                            continue;
                        }
                    }

                    var rec = new MapoutFileRecord
                    {
                        Id = line.LineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionCode),
                        TaxYear = line.GetValue(TrueAutomationDataColumn.FieldNames.TaxYear).StringValue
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
                        line,
                        rec,
                        convertedClientFileInfo,
                        fileDate,
                        subjurisdictionCodeMap,
                        commentCodeMap,
                        holdCodeMap,
                        propertyTypeCodeMap,
                        bankruptcyCodeMap,
                        paidIndicatorCodeMap,
                        cancelIndicatorCodeMap,
                        causeCodeMap,
                        convertedClientFileInfo.Notification,
                        sharedFieldCodeMap,
                        subjurisdictionCache,
                        ignoredSubjurisdictionCodes,
                        jurisdiction);
                    FixAddressAndSetReturnIndicator(
                        line,
                        rec,
                        convertedClientFileInfo.Notification,
                        jurisdictionCode,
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

        private IEnumerable<DataloadFileLine> ReadLines(string dataFile, string secondaryFile)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, dataFile);
            var lineNumber = -1;
            string partialLine = null;
            foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(filePath)).Result)
            {
                lineNumber++;
                if (!TrueAutomationDataColumn.IsEndOfLineIndex(line.Length))
                {
                    // handle embedded newline (single char) in one field by combining two lines if first is too short
                    if (partialLine is null)
                    {
                        partialLine = line;
                        continue;
                    }

                    var assembledLine = partialLine + line;
                    if (TrueAutomationDataColumn.IsEndOfLineIndex(line.Length))
                    {
                        // no lost characters
                        yield return new DataloadFileLine(assembledLine, lineNumber, TrueAutomationDataColumn.GetField);
                    }

                    // one or more lost characters, assume one
                    assembledLine = partialLine + " " + line;
                    yield return new DataloadFileLine(assembledLine, lineNumber, TrueAutomationDataColumn.GetField);
                    partialLine = null;
                    continue;
                }

                yield return new DataloadFileLine(line, lineNumber, TrueAutomationDataColumn.GetField);
            }

            if (!(secondaryFile is null))
            {
                var secondaryFilePath = Path.Combine(dataloadDirectory, secondaryFile);
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(secondaryFilePath)).Result.Select((x, i) => new DataloadFileLine(x, i, TrueAutomationDataColumn.GetField)))
                {
                    yield return line;
                }
            }
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.BankruptcyMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.CancelIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.CommentMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        [CanBeNull]
        private static decimal? GetMaintenanceOperationsTax(DataloadFileFieldValue sourceValue, Notification notification)
        {
            if (sourceValue.StringValue.Length == 0)
            {
                return null;
            }

            var rtn = sourceValue.TryGetDecimalValue(0);
            if (rtn is null)
            {
                notification.Add(Notification.WarningFor("Non-numeric M&O Tax amount " + sourceValue + " on line " + sourceValue.LineNumber));
                return 0;
            }

            return rtn / 100m;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        [CanBeNull]
        private static decimal? GetInterestSinkingTax(DataloadFileFieldValue sourceValue, Notification notification)
        {
            if (sourceValue.StringValue.Length == 0)
            {
                return null;
            }

            var rtn = sourceValue.TryGetDecimalValue(0);
            if (rtn is null)
            {
                notification.Add(Notification.WarningFor("Non-numeric I&S Tax amount " + sourceValue + " on line " + sourceValue.LineNumber));
                return 0;
            }

            return rtn / 100m;
        }

        [CanBeNull]
        private static string GetCause(DataloadFileFieldValue suitTest, DataloadFileFieldValue cause, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup causeCodeMap, string recAccountNumber)
        {
            var suitTestValue = suitTest.StringValue;
            var causeValue = cause.StringValue;
            if (causeValue.Length > 0 && causeValue.Any(x => x != '0'))
            {
                return causeValue;
            }

            if (suitTestValue.Length == 0)
            {
                if (causeValue.Length == 0 || causeValue.All(x => x == '0'))
                {
                    return null;
                }

                return causeValue;
            }

            var mappingCode = causeCodeMap.TryGetMatch(suitTestValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SuitCauseMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTestValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.SuitCauseMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static string GetLegalDescription(DataloadFileLine line)
        {
            var rtn = line.GetValue(TrueAutomationDataColumn.FieldNames.Desc1).StringValue;
            var b = line.GetValue(TrueAutomationDataColumn.FieldNames.Desc2).StringValue;
            if (b.Length > 0 && rtn.Length > 0)
            {
                rtn += " " + b;
            }

            var c = line.GetValue(TrueAutomationDataColumn.FieldNames.Desc3).StringValue;
            if (c.Length > 0 && rtn.Length > 0)
            {
                rtn += " " + c;
            }

            var d = line.GetValue(TrueAutomationDataColumn.FieldNames.Desc4).StringValue;
            if (d.Length > 0 && rtn.Length > 0)
            {
                rtn += " " + d;
            }

            rtn = rtn.Replace("  ", " ").Trim();
            return rtn;
        }

        private static string GetGeoNumber(DataloadFileLine line, string sourceValue, MapoutFileRecord rec)
        {
            var jurisdictionCode = rec.JurisdictionCode;
            if (jurisdictionCode == "L029AD")
            {
                var a = line.GetValue(TrueAutomationDataColumn.FieldNames.OwnerId).StringValue.Trim();
                var b = a.Substring(a.Length - 6);
                return sourceValue + b;
            }

            if (jurisdictionCode == "L014")
            {
                return sourceValue + line.GetValue(TrueAutomationDataColumn.FieldNames.OwnerId).StringValue.Trim();
            }

            var dataloadFileFieldValue = line.GetValue(TrueAutomationDataColumn.FieldNames.GeoNumber, false);
            return dataloadFileFieldValue.StringValue.Substring(0, Math.Min(30, dataloadFileFieldValue.StringValue.Length)).Trim();
        }

        private static void DoPostProcessing(DataloadFileLine line,
            MapoutFileRecord rec,
            ConvertedClientFileInfo convertedClientFileInfo,
            DateTime fileDate,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup commentCodeMap,
            DataloadMappingCodeGroup holdCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup bankruptcyCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            DataloadMappingCodeGroup cancelIndicatorCodeMap,
            DataloadMappingCodeGroup causeCodeMap,
            Notification notification,
            DataloadMappingCodeGroup sharedFieldCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            var taxDueMAndO = line.GetValue(TrueAutomationDataColumn.FieldNames.TaxDueMO);
            rec.MaintenanceOperationsTax = GetMaintenanceOperationsTax(taxDueMAndO, notification);
            var taxDueIAndS = line.GetValue(TrueAutomationDataColumn.FieldNames.TaxDueIS);
            rec.InterestSinkingTax = GetInterestSinkingTax(taxDueIAndS, notification);
            rec.BaseTax = (rec.MaintenanceOperationsTax ?? 0) + (rec.InterestSinkingTax ?? 0);
            rec.LegalDescription = GetLegalDescription(line);
            rec.ReturnIndicator = line.GetValue(TrueAutomationDataColumn.FieldNames.Undelivered).StringValue;
            rec.GeoNumber = GetGeoNumber(line, line.GetValue(TrueAutomationDataColumn.FieldNames.GeoNumber).StringValue, rec);
            var jurisdictionKey = rec.JurisdictionCode;
            var taxYear = rec.TaxYear;
            {
                // scope local variables
                var adjCode = line.GetValue(TrueAutomationDataColumn.FieldNames.SuitTest);
                var codeMatchesAny = ConvertGdsToMapoutFile.CodeInSharedFieldMatchesAnyRule(adjCode, sharedFieldCodeMap);

                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : GetCause(adjCode, line.GetValue(TrueAutomationDataColumn.FieldNames.Cause), convertedClientFileInfo, causeCodeMap, rec.AccountNumber);
                var theirSubjurisdictionCode = line.GetValue(TrueAutomationDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(adjCode, taxYear, theirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                var geoNumber = rec.GeoNumber;

                rec.HoldIndicator = GetHoldIndicator(adjCode, geoNumber, jurisdictionKey, convertedClientFileInfo, holdCodeMap, rec.AccountNumber, codeMatchesAny && holdCodeMap.IsSharedField);
                rec.Comment = GetComment(adjCode, convertedClientFileInfo, commentCodeMap, rec.AccountNumber, codeMatchesAny && commentCodeMap.IsSharedField);
                rec.CancelIndicator = GetCancelIndicator(adjCode, convertedClientFileInfo, cancelIndicatorCodeMap, rec.AccountNumber, codeMatchesAny && cancelIndicatorCodeMap.IsSharedField);
                var payType = line.GetValue(TrueAutomationDataColumn.FieldNames.PayType).StringValue;
                rec.PaidIndicator = GetPaidIndicator(adjCode, payType, taxYear, jurisdictionKey, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber, codeMatchesAny && paidIndicatorCodeMap.IsSharedField);
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(adjCode, convertedClientFileInfo, bankruptcyCodeMap, rec.AccountNumber, codeMatchesAny && bankruptcyCodeMap.IsSharedField);
            }
            {
                // scope local variables
                var billType = line.GetValue(TrueAutomationDataColumn.FieldNames.BillType).StringValue;
                var effectiveDate = line.GetValue(TrueAutomationDataColumn.FieldNames.EffectiveDate, false);
                var effectiveDateStr = effectiveDate.StringValue.Substring(0, Math.Min(8, effectiveDate.StringValue.Length));
                var riResult = GetRollbackIndicator(taxYear, billType, effectiveDateStr, jurisdictionKey, rec.SubjurisdictionCode, fileDate);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }
            {
                // scope local variables
                var propertyTypeCode = line.GetValue(TrueAutomationDataColumn.FieldNames.PropertyType, false);
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(propertyTypeCode, jurisdictionKey, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
                rec.PropertyType = propertyType;
                if (!(rec.SubjurisdictionCode is null) && rec.SubjurisdictionCode != "X")
                {
                    // ReSharper disable once AssignNullToNotNullAttribute
                    var subjurisdictionKey = Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode);
                    var subjurisdiction = subjurisdictionCache.TryGet(subjurisdictionKey);
                    if (!(subjurisdiction is null))
                    {
                        if (flag3311)
                        {
                            if (subjurisdiction.Fee3311Enabled)
                            {
                                rec.Law3311Flag = "Y";
                            }
                        }
                    }
                    else
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Subjurisdiction " + rec.SubjurisdictionCode + " was used for account " + rec.AccountNumber + " due to a converter rule - that subjurisdiction needs to be created."));
                        subjurisdictionCache.Add(new Subjurisdiction { SubjurisdictionCode = rec.SubjurisdictionCode, Jurisdiction = jurisdiction });
                    }
                }
            }
        }

        private void FixAddressAndSetReturnIndicator(DataloadFileLine line,
            MapoutFileRecord rec,
            Notification notification,
            string jurisdictionKey,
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
                line.GetValue(TrueAutomationDataColumn.FieldNames.Name2).StringValue,
                line.GetValue(TrueAutomationDataColumn.FieldNames.Address1).StringValue,
                line.GetValue(TrueAutomationDataColumn.FieldNames.Address2).StringValue,
            };
            var untrimmedValue = line.GetValue(TrueAutomationDataColumn.FieldNames.Zip, false).StringValue.Replace("\x00", "0");
            var zipCode = untrimmedValue.Substring(0, 5).Trim();
            var zipPlus = untrimmedValue.Substring(6, 4).Trim();
            var city = line.GetValue(TrueAutomationDataColumn.FieldNames.City).StringValue.Trim();
            var state = line.GetValue(TrueAutomationDataColumn.FieldNames.State).StringValue;
            var name1 = line.GetValue(TrueAutomationDataColumn.FieldNames.Name1).StringValue;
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
            rec.ReturnIndicator = result.IsReturn ? "Y" : GetReturnIndicator(jurisdictionKey, rec);
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        [CanBeNull]
        private static string GetBankruptcyCode(DataloadFileFieldValue adjCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup bankruptcyCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (adjCode.Length == 0)
            {
                return null;
            }

            var mappingCode = bankruptcyCodeMap.TryGetMatch(adjCode.StringValue, adjCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.BankruptcyMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(adjCode.StringValue, adjCode.LineNumber, recAccountNumber, MappingCodeType.BankruptcyMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetPaidIndicator(DataloadFileFieldValue adjCode, string payType, string taxYear, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (adjCode.Length == 0)
            {
                return null;
            }

            var mappingCode = paidIndicatorCodeMap.TryGetMatch(adjCode.StringValue, adjCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(adjCode.StringValue, adjCode.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;

            if (!(rtn is null))
            {
                return rtn;
            }

            switch (payType)
            {
                case "H":
                    return "H";
                case "Q":
                    return "Q";
            }

            return null;
        }

        [CanBeNull]
        private static string GetCancelIndicator(DataloadFileFieldValue adjCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup cancelIndicatorCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (adjCode.Length == 0)
            {
                return null;
            }

            var mappingCode = cancelIndicatorCodeMap.TryGetMatch(adjCode.StringValue, adjCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CancelIndicatorMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(adjCode.StringValue, adjCode.LineNumber, recAccountNumber, MappingCodeType.CancelIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetComment(DataloadFileFieldValue adjCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup commentCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (adjCode.Length == 0)
            {
                return null;
            }

            var mappingCode = commentCodeMap.TryGetMatch(adjCode.StringValue, adjCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CommentMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(adjCode.StringValue, adjCode.LineNumber, recAccountNumber, MappingCodeType.CommentMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var propertyTypeStr = propertyTypeCode.StringValue;
            if (propertyTypeCode.Length > 1)
            {
                propertyTypeStr = propertyTypeCode.Substring(0, 1) + propertyTypeCode.Substring(1).TrimEnd();
                if (propertyTypeStr.Trim().Length == 0)
                {
                    // just mark it as unknown type per Cindy
                    return new Tuple<string, bool>("X", false);
                }
            }

            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeStr, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeStr, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            var setLaw3311Flag = false;
            if (rtn == "P")
            {
                switch (jurisdictionKey)
                {
                    case "L014":
                    case "L025AD":
                    case "L029AD":
                    case "L221AD":
                    case "L209AD":
                        setLaw3311Flag = true;

                        break;
                }
            }

            if (rtn is null)
            {
                var partialMessage = "Unknown Property Type '" + propertyTypeCode + "' on line ";
                var match = convertedClientFileInfo.Notification.Messages.Where(x => x.Severity == NotificationSeverity.Error).FirstOrDefault(x => x.Message.StartsWith(partialMessage));
                if (match is null)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor(partialMessage + propertyTypeCode.LineNumber));
                }

                rtn = "X";
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        [CanBeNull]
        private static string GetSubjurisdictionCode(DataloadFileFieldValue adjCode, string taxYear, DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (adjCode.StringValue == "BPP04" && rtn == "BPP")
            {
                rtn = "BP4";
            }
            else if (taxYear == "2004" && (rtn == "BPP" || rtn == "UPP"))
            {
                rtn = "BP4";
            }

            if (rtn is null)
            {
                if (!(mappingCode is null) && mappingCode.Ignore)
                {
                    return null;
                }

                var partialMessage = "Unknown Subjurisdiction for " + theirSubjurisdictionCode + " on line ";
                var match = convertedClientFileInfo.Notification.Messages.Where(x => x.Severity == NotificationSeverity.Error).FirstOrDefault(x => x.Message.StartsWith(partialMessage));
                if (match is null)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor(partialMessage + theirSubjurisdictionCode.LineNumber));
                }

                rtn = "X";
            }

            return rtn;
        }

        private static RollbackPair GetRollbackIndicator(string taxYear, string billType, string effectiveDate, string jurisdictionKey, string subjurisdictionCode, DateTime fileDate)
        {
            // Handle specific jurisdiction logic first, as it's a fast path
            if (jurisdictionKey == "L209AD" && taxYear == "1996" && subjurisdictionCode == "SHD")
            {
                return new RollbackPair("Y", "19970601");
            }

            // Standardize effectiveDate string once to avoid repeated operations
            var standardizedEffectiveDate = effectiveDate.Trim();

            // Specific logic for L221AD
            if (jurisdictionKey == "L221AD" && standardizedEffectiveDate.Length == 8 && standardizedEffectiveDate.StartsWith("0101"))
            {
                standardizedEffectiveDate = "0131" + standardizedEffectiveDate.Substring(4);
            }

            // Check for invalid date length early
            if (standardizedEffectiveDate.Length < 8)
            {
                return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            // Only perform date parsing if it's necessary for the current billType

            // S or MCS
            if (billType == "S" || billType == "MCS")
            {
                if (!int.TryParse(taxYear, out var parsedTaxYear)) return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);

                var effectiveDateYear = standardizedEffectiveDate.Substring(4);
                var effectiveDateMonth = standardizedEffectiveDate.Substring(0, 2);
                var effectiveDateDay = standardizedEffectiveDate.Substring(2, 2);

                if (!int.TryParse(effectiveDateYear, out var year) ||
                    !int.TryParse(effectiveDateMonth, out var month) ||
                    !int.TryParse(effectiveDateDay, out var day))
                {
                    return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
                }

                var effectiveDateTime = new DateTime(year, month, day);
                var dueDate = new DateTime(parsedTaxYear + 1, 1, 31);

                if (effectiveDateTime != dueDate)
                {
                    return new RollbackPair("S", effectiveDateTime.AddDays(1).ToString("yyyyMMdd"));
                }
            }

            // L or MCL
            if (billType == "L" || billType == "MCL")
            {
                if (!int.TryParse(taxYear, out var parsedTaxYear)) return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);

                var effectiveDateYear = standardizedEffectiveDate.Substring(4);
                var effectiveDateMonth = standardizedEffectiveDate.Substring(0, 2);
                var effectiveDateDay = standardizedEffectiveDate.Substring(2, 2);

                if (!int.TryParse(effectiveDateYear, out var year) ||
                    !int.TryParse(effectiveDateMonth, out var month) ||
                    !int.TryParse(effectiveDateDay, out var day))
                {
                    return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
                }

                var effectiveDateTime = new DateTime(year, month, day);
                var dueDate = new DateTime(parsedTaxYear + 1, 1, 31);

                if (effectiveDateTime >= dueDate)
                {
                    if (effectiveDateTime <= fileDate)
                    {
                        return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
                    }
                    return new RollbackPair("S", effectiveDateTime.AddDays(1).ToString("yyyyMMdd"));
                }
            }

            // R
            if (billType == "R")
            {
                if (!int.TryParse(taxYear, out var parsedTaxYear)) return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);

                var effectiveDateYear = standardizedEffectiveDate.Substring(4);
                var effectiveDateMonth = standardizedEffectiveDate.Substring(0, 2);
                var effectiveDateDay = standardizedEffectiveDate.Substring(2, 2);

                if (!int.TryParse(effectiveDateYear, out var year) ||
                    !int.TryParse(effectiveDateMonth, out var month) ||
                    !int.TryParse(effectiveDateDay, out var day))
                {
                    return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
                }

                var effectiveDateTime = new DateTime(year, month, day);
                var dueDate = new DateTime(parsedTaxYear + 1, 1, 31);

                if (effectiveDateTime > dueDate)
                {
                    return new RollbackPair("S", effectiveDateTime.AddDays(1).ToString("yyyyMMdd"));
                }
            }

            // Default return
            return new RollbackPair("", GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
        }
        
        [CanBeNull]
        private static string GetHoldIndicator(DataloadFileFieldValue adjCode, string geoNumber, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (adjCode.Length == 0)
            {
                return null;
            }

            if (jurisdictionKey == "L046")
            {
                if (geoNumber.StartsWith("878"))
                {
                    return "Y";
                }
            }

            var mappingCode = holdCodeMap.TryGetMatch(adjCode.StringValue, adjCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(adjCode.StringValue, adjCode.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
            }

            var rtn = mappingCode?.OurCode;

            return rtn;
        }

        private static string GetReturnIndicator(string jurisdictionCode, MapoutFileRecord rec)
        {
            var rtn = "";
            if (jurisdictionCode == "L221AD")
            {
                if (rec.ReturnIndicator == "N")
                {
                    rtn = "Y";
                }
            }

            return rtn;
        }

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            if (!(request.Write is null))
            {
                return Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.SecondaryFilePath, request.MaxTaxYearWanted, request.Write);
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var result = Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.SecondaryFilePath, request.MaxTaxYearWanted, Write, outputFilePath);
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
                [CanBeNull] string secondaryFilePath,
                string maxTaxYearWanted,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                SecondaryFilePath = secondaryFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                Write = write;
            }

            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DataFilePath { get; }
            [CanBeNull]
            public string SecondaryFilePath { get; }
            public string MaxTaxYearWanted { get; }
        }
    }
}