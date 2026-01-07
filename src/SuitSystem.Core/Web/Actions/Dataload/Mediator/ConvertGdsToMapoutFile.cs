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

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertGdsToMapoutFile : RequestHandler<ConvertGdsToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertGdsToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private IEnumerable<DataloadFileLine> SortedLines(string dataFile, GdsDataColumn.SubType subType)
        {
            var dataloadFileLines = _mediator.Send(new ReadLinesFromFile.Request(dataFile)).Result.Select((x, i) => x.Length == 0 ? null : new DataloadFileLine(x, i, y => GdsDataColumn.GetField(subType, y), subType == GdsDataColumn.SubType.CsvStarting201909 ? DataColumnTools.GetCsvFieldValues(x) : null));
            return dataloadFileLines.Where(x => !(x is null)).OrderBy(x => x.GetValue(GdsDataColumn.FieldNames.AccountNumber).StringValue);
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string dataFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var convertedClientFileInfo = new ConvertedClientFileInfo
            {
                MapoutFileName = outFile
            };
            var businessStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressBusinessStringMatches.Request()).Result);
            var addressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressStreetStringMatches.Request()).Result);
            var commentStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCommentStringMatches.Request()).Result);
            var careOfStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCareOfStringMatches.Request()).Result);
            var undeliverableStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result);
            var foreignAddressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressForeignAddressStringMatches.Request()).Result);

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionCode);
            var clientSharedFields = ClientSharedFields.Gds;
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.SubjurisdictionMappingCode, clientSharedFields);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode.ToLower()).ToHashSet();
            var commentCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CommentMappingCode, clientSharedFields, jurisdictionDataloadMappingCodes.CommentCodePreCheckReplaceRegex);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSharedFields, jurisdictionDataloadMappingCodes.HoldCodePrePreCheckReplaceRegex);
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PropertyTypeMappingCode, clientSharedFields);
            var bankruptcyCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.BankruptcyMappingCode, clientSharedFields);
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSharedFields);
            var cancelIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CancelIndicatorMappingCode, clientSharedFields);
            var causeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.SuitCauseMappingCode, clientSharedFields);
            var sharedFieldCodeMap = new DataloadMappingCodeGroup(clientSharedFields.CodeTypesThatComeFromTheSameClientField
                .Select(x => x.GetDataMappingCodes(jurisdictionDataloadMappingCodes))
                .SelectMany(x => x)
                .ToList());

            var cityStateZipList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipList);

            var firstLine = FileType.GetFirstLine(dataFile);
            var subType = GdsDataColumn.GetSubType(firstLine);
            if (subType == GdsDataColumn.SubType.Unknown)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (column positions or counts have changed)."));
                return convertedClientFileInfo;
            }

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

                var accountsSeen = new Dictionary<string, int>();
                foreach (var line in SortedLines(dataFile, subType))
                {
                    if (line is null)
                    {
                        continue; // blank line in middle of file bugz: 76367
                    }

                    if (subType == GdsDataColumn.SubType.CsvStarting201909 && line.LineNumber == 1)
                    {
                        continue;
                    }

                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    // if (line.LineNumber < 11866)
                    // {
                    // 	continue;
                    // }

                    var notification = GdsDataColumn.VerifyColumns(subType, line);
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

                    var amountsToEmit = new[] { GdsDataColumn.FieldNames.BaseTax, GdsDataColumn.FieldNames.LateRendition, GdsDataColumn.FieldNames.LateAg, GdsDataColumn.FieldNames.LateOther }
                        .Select(x => new AmountAndType(line.GetValue(x).GetDecimalValue(2), x))
                        .Where(x => x.AmountDue > 0)
                        .ToList();

                    foreach (var amountToEmit in amountsToEmit)
                    {
                        // we have to emit a full row for each of the amount types
                        var rec = new MapoutFileRecord
                        {
                            Id = line.LineNumber.ToString(),
                            JurisdictionCode = jurisdictionCode,
                            TaxYear = line.GetValue(GdsDataColumn.FieldNames.TaxYear).StringValue,
                            AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(line.GetValue(GdsDataColumn.FieldNames.AccountNumber).StringValue, jurisdictionCode),
                            GeoNumber = line.GetValue(GdsDataColumn.FieldNames.GeoNumber).StringValue,
                            BaseTax = line.GetValue(GdsDataColumn.FieldNames.BaseTax).GetDecimalValue(2),
                            LegalInfo = new LegalInfo { Acres = line.GetValue(GdsDataColumn.FieldNames.Acres).TryGetDecimalValue(4) }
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
                            amountToEmit,
                            sharedFieldCodeMap,
                            subjurisdictionCache,
                            ignoredSubjurisdictionCodes,
                            jurisdiction,
                            subType);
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

            return convertedClientFileInfo;
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime currentDate)
        {
            jurisdictionDataloadMappingCodes.BankruptcyMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.CancelIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.CommentMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
            jurisdictionDataloadMappingCodes.CauseMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = currentDate);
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
            AmountAndType amountToEmit,
            DataloadMappingCodeGroup sharedFieldCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction,
            GdsDataColumn.SubType subType)
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            var taxYear = rec.TaxYear.GetYear();
            rec.BaseTax = GetBaseTax(taxYear, amountToEmit);

            {
                // scope local vars
                var jurisdictionKey = rec.JurisdictionCode;
                var theirSubjurisdictionCode = line.GetValue(GdsDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(taxYear, jurisdictionKey, theirSubjurisdictionCode, amountToEmit, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                var altDelinquencyDate = line.GetValue(GdsDataColumn.FieldNames.AltDelinquencyDate, false);
                var delinquencyDate = subType == GdsDataColumn.SubType.FlatBefore201909 ? altDelinquencyDate : line.GetValue(GdsDataColumn.FieldNames.DelinquencyDate, false);
                var riResult = GetRollbackIndicator(taxYear, amountToEmit, delinquencyDate, altDelinquencyDate, jurisdictionKey, theirSubjurisdictionCode, fileDate, convertedClientFileInfo);
                if (!(riResult is null))
                {
                    rec.RollbackSupIndicator = riResult.RollbackIndicator;
                    rec.RollbackSupDate = riResult.RollbackDate;
                }

                var propertyTypeCode = line.GetValue(GdsDataColumn.FieldNames.PropertyType);
                var accountNumber = line.GetValue(GdsDataColumn.FieldNames.AccountNumber).StringValue;
                var geoNumber = rec.GeoNumber;
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(propertyTypeCode, geoNumber, accountNumber, jurisdictionKey, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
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

                var desc1 = line.GetValue(GdsDataColumn.FieldNames.Description1).StringValue;
                var desc2 = line.GetValue(GdsDataColumn.FieldNames.Description2).StringValue;
                var desc3 = line.GetValue(GdsDataColumn.FieldNames.Description3).StringValue;
                var desc4 = line.GetValue(GdsDataColumn.FieldNames.Description4).StringValue;
                rec.LegalDescription = GetLegalDescription(rec.PropertyType, rec.JurisdictionCode, desc1, desc2, desc3, desc4, geoNumber);
            }

            {
                // scope local vars
                var suitTestCode = line.GetValue(GdsDataColumn.FieldNames.SuitTest);
                var codeMatchesAny = CodeInSharedFieldMatchesAnyRule(suitTestCode, sharedFieldCodeMap);

                rec.HoldIndicator = GetHoldIndicator(suitTestCode, convertedClientFileInfo, holdCodeMap, rec.AccountNumber, codeMatchesAny && holdCodeMap.IsSharedField);
                rec.Comment = GetComment(suitTestCode, convertedClientFileInfo, commentCodeMap, rec.AccountNumber, codeMatchesAny && commentCodeMap.IsSharedField);
                rec.CancelIndicator = GetCancelIndicator(suitTestCode, convertedClientFileInfo, cancelIndicatorCodeMap, rec.AccountNumber, codeMatchesAny && cancelIndicatorCodeMap.IsSharedField);
                rec.PaidIndicator = GetPaidIndicator(suitTestCode, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber, codeMatchesAny && paidIndicatorCodeMap.IsSharedField);
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(suitTestCode, convertedClientFileInfo, bankruptcyCodeMap, rec.AccountNumber, codeMatchesAny && bankruptcyCodeMap.IsSharedField);
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : GetCause(suitTestCode, convertedClientFileInfo, causeCodeMap, rec.AccountNumber, codeMatchesAny && causeCodeMap.IsSharedField);
            }
        }

        public static bool CodeInSharedFieldMatchesAnyRule(DataloadFileFieldValue suitTestCode, DataloadMappingCodeGroup sharedFieldCodeMap)
        {
            var result = sharedFieldCodeMap.MatchesAnyRule(suitTestCode.StringValue);
            return result;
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
            var addressLines = new[]
            {
                line.GetValue(GdsDataColumn.FieldNames.Address1).StringValue,
                line.GetValue(GdsDataColumn.FieldNames.Address2).StringValue,
                line.GetValue(GdsDataColumn.FieldNames.Address3).StringValue,
                line.GetValue(GdsDataColumn.FieldNames.Address4).StringValue
            };
            var name1 = line.GetValue(GdsDataColumn.FieldNames.Name).StringValue;
            var zipCode = line.GetValue(GdsDataColumn.FieldNames.ZipCode).StringValue;
            var zipPlus = zipCode.Length > 5 ? zipCode.Substring(5) : "";
            zipCode = zipCode.Length > 5 ? zipCode.Substring(0, 5) : zipCode;
            rec.OriginalName1 = name1;

            var result = _mediator.Send(new StandardizeDataloadAddress.Request(
                name1,
                addressLines,
                null,
                null,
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

        [CanBeNull]
        private static string GetCause(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup causeCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = causeCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SuitCauseMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.SuitCauseMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static decimal GetBaseTax(int taxYear, AmountAndType amountAndType)
        {
            if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateRendition)
            {
                return taxYear >= 2004 ? amountAndType.AmountDue : 0;
            }

            return amountAndType.AmountDue;
        }

        private static string GetLegalDescription(string propertyType, string jurisdictionCode, string desc1, string desc2, string desc3, string desc4, string geoNumber)
        {
            var legalDesc = (((desc1 + " " + desc2).Trim() + " " + desc3).Trim() + " " + desc4).Trim();
            if (jurisdictionCode == "L092S2" && propertyType == "R")
            {
                // Pine Tree ISD only; wants Geo# embedded in legal
                legalDesc = ("GEO# " + geoNumber + " " + legalDesc).Trim();
            }

            return legalDesc;
        }

        [CanBeNull]
        private static string GetSubjurisdictionCode(int taxYear, string jurisdictionKey, DataloadFileFieldValue theirSubjurisdictionCode, AmountAndType amountAndType, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            if (amountAndType.FieldName != GdsDataColumn.FieldNames.BaseTax)
            {
                switch (jurisdictionKey)
                {
                    case "L092S1":
//						if (amountAndType.AmountDue > 0)  always true						
                    {
                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateRendition)
                        {
                            if (taxYear == 2004)
                            {
                                return "BP4";
                            }

                            if (taxYear > 2004)
                            {
                                switch (theirSubjurisdictionCode.StringValue)
                                {
                                    case "104":
                                        return "BPP";
                                    case "901":
                                        return "BPS";
                                    case "107":
                                        return "BPW";
                                }
                            }

                            return null;
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateAg)
                        {
                            return "LT ";
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateOther)
                        {
                            return "OTH";
                        }
                    }

                        break;
                    case "L047":
//						if (amountAndType.AmountDue > 0)  always true
                    {
                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateRendition)
                        {
                            if (taxYear == 2004)
                            {
                                return "BP4";
                            }

                            if (taxYear > 2004)
                            {
                                return "BPP";
                            }

                            return null;
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateAg)
                        {
                            return "LT ";
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateOther)
                        {
                            return "OTH";
                        }
                    }

                        break;
                    default:
//						if (amountAndType.AmountDue > 0)  always true
                    {
                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateRendition)
                        {
                            if (taxYear == 2004)
                            {
                                return "LRN";
                            }

                            if (taxYear > 2004)
                            {
                                return "LRP";
                            }

                            return null;
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateAg)
                        {
                            return "LAG";
                        }

                        if (amountAndType.FieldName == GdsDataColumn.FieldNames.LateOther)
                        {
                            return "OTH";
                        }
                    }

                        break;
                }
            }

            if (theirSubjurisdictionCode.Length == 0)
            {
                return null;
            }

            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (!(mappingCode is null) && string.IsNullOrEmpty(rtn))
            {
                return null;
            }

            switch (jurisdictionKey)
            {
                case "L001S4":
                    if (mappingCode is null)
                    {
                        rtn = "908";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
                case "L047":
                case "L072":
                    if (mappingCode is null)
                    {
                        rtn = "000";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
                case "L092S1":
                    if (mappingCode is null)
                    {
                        rtn = "901";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
                case "L092S2":
                    if (mappingCode is null)
                    {
                        rtn = "904";
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Unknown subjurisdiction code " + theirSubjurisdictionCode + " in " + jurisdictionKey + " on line " + theirSubjurisdictionCode.LineNumber + " -- using " + rtn));
                    }

                    break;
            }

            return rtn;
        }

        [CanBeNull]
        private static RollbackPair GetRollbackIndicator(
            int taxYear,
            AmountAndType amountToEmit,
            DataloadFileFieldValue delinquencyDate,
            DataloadFileFieldValue altDelinquencyDate,
            string jurisdictionKey,
            DataloadFileFieldValue theirSubjurisdictionCode,
            DateTime fileDate,
            ConvertedClientFileInfo convertedClientFileInfo)
        {
            if (jurisdictionKey == "L092S1")
            {
                if (amountToEmit.FieldName != GdsDataColumn.FieldNames.BaseTax && taxYear == 2008 && theirSubjurisdictionCode.StringValue == "901")
                {
                    if (amountToEmit.FieldName == GdsDataColumn.FieldNames.LateRendition)
                    {
                        return new RollbackPair("T", "20090401");
                    }

                    if (amountToEmit.FieldName == GdsDataColumn.FieldNames.LateAg)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("LATE-AG-AMT on ISD 2008 on line " + theirSubjurisdictionCode.LineNumber));
                    }

                    if (amountToEmit.FieldName == GdsDataColumn.FieldNames.LateOther)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("OTHER-AMT on ISD 2008 on line " + theirSubjurisdictionCode.LineNumber));
                    }

                    return null;
                }

                if (taxYear == 2008 && theirSubjurisdictionCode.StringValue == "901")
                {
                    return new RollbackPair("T", "20090401");
                }
            }

            var delinquencyDateStringValue = altDelinquencyDate.StringValue;
            if (delinquencyDateStringValue.Length == 0 ||
                DataColumnContentType.Zeroes.IsValid(delinquencyDateStringValue))
            {
                delinquencyDateStringValue = delinquencyDate.StringValue;
            }

            if (delinquencyDateStringValue.Length == 0 ||
                delinquencyDateStringValue == "99991231" ||
                DataColumnContentType.Zeroes.IsValid(delinquencyDateStringValue))
            {
                return null;
            }

            var delinquencyDateValue = delinquencyDate.TryGetDate();
            var altDelinquencyDateValue = altDelinquencyDate.TryGetDate();

            var useAltDate = !delinquencyDateValue.HasValue;
            if (!useAltDate && altDelinquencyDateValue.HasValue)
            {
                useAltDate = altDelinquencyDateValue > delinquencyDateValue;
            }

            var iDelinquencyDate = useAltDate ? altDelinquencyDateValue : delinquencyDateValue;
            if (!iDelinquencyDate.HasValue)
            {
                convertedClientFileInfo.Notification.Add(Notification.InfoFor("invalid " + (useAltDate ? "ALT_DELQ_DATE" : "DELINQUENCY_DATE") + " on line " + theirSubjurisdictionCode.LineNumber));
                return null;
            }

            if (iDelinquencyDate < fileDate)
            {
                return null;
            }

            return new RollbackPair("S", delinquencyDateStringValue);
        }

        [CanBeNull]
        private static string GetHoldIndicator(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = holdCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
            }

            var rtn = mappingCode?.OurCode;

            return rtn;
        }

        private static string TestPropertyTypeCode(DataloadFileFieldValue propertyTypeCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, string geoNumber, string accountNumber, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var a = accountNumber.Length > 0 ? accountNumber.Substring(0, 1) : "";
            var b = geoNumber.Length > 0 ? geoNumber.Substring(0, 1) : "";

            switch (jurisdictionKey)
            {
                case "L092S2":
                {
                    if (propertyTypeCode.Length == 0)
                    {
                        return new Tuple<string, bool>("O", false);
                    }

                    if (a == "M")
                    {
                        if (propertyTypeCode.StringValue == "M")
                        {
                            return new Tuple<string, bool>("O", false);
                        }

                        return new Tuple<string, bool>("M", true);
                    }

                    if (b == "A" && propertyTypeCode.StringValue == "R")
                    {
                        return new Tuple<string, bool>("O", false);
                    }

                    if (a == "B")
                    {
                        return new Tuple<string, bool>("M", true);
                    }

                    var rtn = TestPropertyTypeCode(propertyTypeCode, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                    if (rtn == "P" || rtn == "M")
                    {
                        return new Tuple<string, bool>(rtn, true);
                    }

                    return new Tuple<string, bool>(rtn, false);
                }
                case "L072":
                case "L092S1":
                {
                    var rtn = TestPropertyTypeCode(propertyTypeCode, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                    if (rtn == "P")
                    {
                        return new Tuple<string, bool>(rtn, true);
                    }

                    return new Tuple<string, bool>(rtn, false);
                }
                default:
                {
                    var rtn = TestPropertyTypeCode(propertyTypeCode, convertedClientFileInfo, propertyTypeCodeMap, recAccountNumber);
                    if (rtn is null)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.WarningFor("Unexpected property type code '" + propertyTypeCode + "' on line " + propertyTypeCode.LineNumber));
                        return new Tuple<string, bool>("R", true);
                    }

                    return new Tuple<string, bool>(rtn, false);
                }
            }
        }

        [CanBeNull]
        private static string GetComment(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup commentCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = commentCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CommentMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.CommentMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetCancelIndicator(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup cancelIndicatorCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = cancelIndicatorCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CancelIndicatorMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.CancelIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetPaidIndicator(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = paidIndicatorCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetBankruptcyCode(DataloadFileFieldValue suitTest, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup bankruptcyCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (suitTest.Length == 0)
            {
                return null;
            }

            var mappingCode = bankruptcyCodeMap.TryGetMatch(suitTest.StringValue, suitTest.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.BankruptcyMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(suitTest.StringValue, suitTest.LineNumber, recAccountNumber, MappingCodeType.BankruptcyMappingCode));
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