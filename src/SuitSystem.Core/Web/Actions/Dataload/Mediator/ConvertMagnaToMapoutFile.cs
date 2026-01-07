using System;
using System.Collections.Generic;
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
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertMagnaToMapoutFile : RequestHandler<ConvertMagnaToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertMagnaToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string accountInfoFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
            var files = _mediator.Send(new GetMagnaDataloadFiles.Request(accountInfoFile)).Result;
            if (files.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No Magna files found. Add one then reload."));
                return convertedClientFileInfo;
            }

            var businessStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressBusinessStringMatches.Request()).Result);
            var addressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressStreetStringMatches.Request()).Result);
            var commentStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCommentStringMatches.Request()).Result);
            var careOfStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCareOfStringMatches.Request()).Result);
            var undeliverableStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result);
            var foreignAddressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressForeignAddressStringMatches.Request()).Result);

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionCode);
            var clientSharedFields = ClientSharedFields.Magna;
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes, ignoreCase:false);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode).ToHashSet();
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes, ignoreCase:false);
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSharedFields, ignoreCase:false);
            var commentCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CommentMappingCode, clientSharedFields, ignoreCase:false);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSharedFields, ignoreCase:false);
            var sharedFieldCodeMap = new DataloadMappingCodeGroup(clientSharedFields.CodeTypesThatComeFromTheSameClientField
                .Select(x => x.GetDataMappingCodes(jurisdictionDataloadMappingCodes))
                .SelectMany(x => x)
                .ToList());

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var commentStringsSeenInDescriptions = new[] { "APPLIED", "FILED", "FORECLOSURE", "LIEN", "NOT KNOWN", "RETD", "RETURNED", "SHERIFFS" };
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
                DataloadFileLine accountInfoLine1 = null;
                DataloadFileLine accountInfoLine2 = null;
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(accountInfoFile)).Result.Select((x, i) => new DataloadFileLine(x,
                             i,
                             y =>
                             {
                                 switch (x[0])
                                 {
                                     case 'A':
                                         return MagnaTypeADataColumn.GetField(y);
                                     case 'B':
                                         return MagnaTypeBDataColumn.GetField(y);
                                     case 'D':
                                         return MagnaTypeDDataColumn.GetField(y);
                                     default:
                                         return null;
                                 }
                             })))
                {
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    switch (line.OriginalString[0])
                    {
                        default:
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Line " + line.LineNumber + " has unsupported record type " + line.OriginalString[0] + "."));
                            continue;
                        case 'A':
                        {
                            accountInfoLine1 = line;
                            var notification = MagnaTypeADataColumn.VerifyColumns(accountInfoLine1);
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

                            accountInfoLine2 = null;
                            continue;
                        }

                        case 'B':
                        {
                            accountInfoLine2 = line;
                            var notification = MagnaTypeBDataColumn.VerifyColumns(accountInfoLine2);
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
                                }
                            }

                            continue;
                        }

                        case 'D':
                        {
                            // ReSharper disable once StringLiteralTypo
                            if (line.OriginalString.StartsWith("DZZZEND"))
                            {
                                continue;
                            }

                            var notification = MagnaTypeDDataColumn.VerifyColumns(line);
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
                        }
                            break;
                        case 'E':
                            continue; // exemptions
                        case 'F':
                            continue; // judgments
                        case 'G':
                            continue; // suspend
                        case 'H':
                            continue; // bankruptcy
                        case 'I':
                            continue; // deferral
                        case 'J':
                            continue; // tax adjustments
                        case 'N':
                            continue; // notes
                        case 'T':
                            continue; // paid taxes
                        case 'V':
                            continue; // value
                        case 'X':
                            continue; // end of file
                    }

                    // ReSharper disable once PossibleNullReferenceException
                    var accountNumber = accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.AccountNumber).StringValue;

//					if (line.LineNumber < 70471)
//					{
//						continue;
//					}

                    foreach (var taxInfo in GetTaxInfo(line))
                    {
                        var rec = new MapoutFileRecord
                        {
                            Id = line.LineNumber.ToString(),
                            JurisdictionCode = jurisdictionCode,
                            AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionCode),
                            GeoNumber = accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.AccountId).StringValue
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

                        rec.TaxRollKey = accountsSeen[rec.AccountNumber].ToString();
                        rec.FileDate = sLastUpdate;

                        DoPostProcessing(
                            taxInfo,
                            rec,
                            accountInfoLine1,
                            accountInfoLine2,
                            convertedClientFileInfo,
                            subjurisdictionCodeMap,
                            propertyTypeCodeMap,
                            paidIndicatorCodeMap,
                            commentStringsSeenInDescriptions,
                            commentCodeMap,
                            holdCodeMap,
                            sharedFieldCodeMap,
                            subjurisdictionCache,
                            ignoredSubjurisdictionCodes,
                            jurisdiction);
                        FixAddressAndSetReturnIndicator(
                            accountInfoLine1,
                            accountInfoLine2,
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
                            commentStringsSeenInDescriptions);
                    }
                }

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        private static IEnumerable<TaxInfo> GetTaxInfo(DataloadFileLine taxInfoLine)
        {
            var columns = MagnaTypeDDataColumn.GetAll()
                .Where(x =>
                    x.TheirFieldName.StartsWith("tax-year") ||
                    x.TheirFieldName.StartsWith("entity-code") ||
                    x.TheirFieldName.StartsWith("sequence-number") ||
                    x.TheirFieldName.StartsWith("tax-amount") ||
                    x.TheirFieldName.StartsWith("delinquent-tax-paid") ||
                    x.TheirFieldName.StartsWith("penalty-and-interest-paid") ||
                    x.TheirFieldName.StartsWith("date-paid") ||
                    x.TheirFieldName.StartsWith("attorney-fees"))
                .OrderBy(x => x.ZeroBasedStartingColumn)
                .ToList();
            for (var i = 1; i <= 7; i++)
            {
                var itsColumns = columns.Where(x => x.TheirFieldName.EndsWith("-" + i)).ToList();
                var taxYearColumn = itsColumns.First();
                var taxYear = taxInfoLine.GetValue(taxYearColumn, false);
                if (string.IsNullOrEmpty(taxYear.StringValue))
                {
                    yield break;
                }

                yield return new TaxInfo
                {
                    TaxYear = taxYear.StringValue,
                    TheirSubjurisdictionCode = taxInfoLine.GetValue(itsColumns[1], false),
                    TaxAmount = taxInfoLine.GetValue(itsColumns[3], false),
                    DelinquentTaxPaid = taxInfoLine.GetValue(itsColumns[4], false),
                };
            }
        }

        private static void SetTaxAmounts(TaxInfo taxInfo, MapoutFileRecord rec)
        {
            rec.TaxYear = taxInfo.TaxYear;
            var tax = taxInfo.TaxAmount.GetDecimalValue(2);
            if (tax > 0)
            {
                var paid = taxInfo.DelinquentTaxPaid.GetDecimalValue(2);
                if (paid > 0)
                {
                    if (paid > tax)
                    {
                        tax = 0;
                    }
                    else
                    {
                        tax -= paid;
                    }
                }
            }
            else
            {
                tax = 0;
            }

            rec.BaseTax = tax;
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.CommentMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static void DoPostProcessing(TaxInfo taxInfo,
            MapoutFileRecord rec,
            DataloadFileLine accountInfoLine1,
            DataloadFileLine accountInfoLine2,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            string[] commentStringsSeenInDescriptions,
            DataloadMappingCodeGroup commentCodeMap,
            DataloadMappingCodeGroup holdCodeMap,
            DataloadMappingCodeGroup sharedFieldCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            SetTaxAmounts(taxInfo, rec);
            {
                // scope local variables
                rec.TheirSubjurisdictionCode = taxInfo.TheirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(taxInfo.TheirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                if (rec.SubjurisdictionCode is null || rec.SubjurisdictionCode == "X")
                {
                    return; // not a client, or a new code
                }
            }
            {
                // scope local variables
                var flags = accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Flags);
                var flagsThatMatchAny = GetFlagsInSharedFieldThatMatchAnyRule(flags, sharedFieldCodeMap);
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : flags.StringValue.Any(x => "JS".Contains(x)) ? "SUIT" : "";

                rec.PaidIndicator = GetPaidIndicator(flags, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber, flagsThatMatchAny);
                rec.Comment = GetComments(flags, convertedClientFileInfo, commentCodeMap, rec.AccountNumber, flagsThatMatchAny);
                rec.HoldIndicator = GetHoldIndicator(flags, convertedClientFileInfo, holdCodeMap, rec.AccountNumber, flagsThatMatchAny);

                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : flags.StringValue.Any(x => x == 'B') ? "BANKRUPTCY" : "";
                var rollCode = accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.RollCode);
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(rollCode, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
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

            var descriptions = new[]
                {
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription1),
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription2),
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription3),
                    accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.LegalDescription4),
                    accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.LegalDescription5)
                }
                .Select(x => x.StringValue)
                .Where(x => !string.IsNullOrEmpty(x))
                .TakeWhile(x => !commentStringsSeenInDescriptions.Any(x.Contains));
            rec.LegalDescription = descriptions.Join(" ");
        }

        private static HashSet<char> GetFlagsInSharedFieldThatMatchAnyRule(DataloadFileFieldValue flags, DataloadMappingCodeGroup sharedFieldCodeMap)
        {
            var result = flags.StringValue.Where(flag => sharedFieldCodeMap.MatchesAnyRule(flag.ToString())).ToHashSet();
            return result;
        }

        private static string GetPaidIndicator(DataloadFileFieldValue flags, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string accountNumber, ICollection<char> flagsThatMatchAny)
        {
            var codes = new List<DataloadMappingCode>();
            if (codes.Count == 0)
            {
                foreach (var flag in flags.StringValue)
                {
                    var code = paidIndicatorCodeMap.TryGetMatch(flag.ToString(), flags.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
                    if (!(code is null))
                    {
                        codes.Add(code);
                        continue;
                    }

                    if (flagsThatMatchAny.Contains(flag) && paidIndicatorCodeMap.IsSharedField)
                    {
                        continue;
                    }

                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(flag.ToString(), flags.LineNumber, accountNumber, MappingCodeType.PaidIndicatorMappingCode));
                }
            }

            var rtn = codes.Any() ? codes.First().OurCode : null;
            return rtn;
        }

        private static string GetComments(DataloadFileFieldValue flags, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup commentCodeMap, string accountNumber, ICollection<char> flagsThatMatchAny)
        {
            var codes = new List<DataloadMappingCode>();
            if (codes.Count == 0)
            {
                foreach (var flag in flags.StringValue)
                {
                    var code = commentCodeMap.TryGetMatch(flag.ToString(), flags.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CommentMappingCode);
                    if (!(code is null))
                    {
                        codes.Add(code);
                        continue;
                    }

                    if (flagsThatMatchAny.Contains(flag) && commentCodeMap.IsSharedField)
                    {
                        continue;
                    }

                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(flag.ToString(), flags.LineNumber, accountNumber, MappingCodeType.CommentMappingCode));
                }
            }

            var rtn = codes.Any() ? codes.Select(x => x.OurCode).Where(x => !(x is null)).Join(", ") : null;
            return rtn;
        }

        private void FixAddressAndSetReturnIndicator(
            DataloadFileLine accountInfoLine1,
            DataloadFileLine accountInfoLine2,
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
            string[] commentStringsSeenInDescriptions)
        {
            var descriptionComments = new[]
                {
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription1).StringValue,
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription2).StringValue,
                    accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.LegalDescription3).StringValue,
                    accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.LegalDescription4).StringValue,
                    accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.LegalDescription5).StringValue
                }
                .SkipWhile(x => !commentStringsSeenInDescriptions.Any(x.Contains))
                .Where(x => !string.IsNullOrEmpty(x)).Join(" ");

            var addressLines = new[] { descriptionComments }.Concat(new[]
            {
                accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Address1).StringValue,
                accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Address2).StringValue,
                accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Address3).StringValue,
                accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Address4).StringValue,
            }).ToArray();

            var zipCode = accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.ZipCode).StringValue;
            var zipPlus = accountInfoLine2.GetValue(MagnaTypeBDataColumn.FieldNames.ZipPlus).StringValue;

            var name1 = accountInfoLine1.GetValue(MagnaTypeADataColumn.FieldNames.Name).StringValue;
            rec.OriginalName1 = name1;

            var result = _mediator.Send(new StandardizeDataloadAddress.Request(
                name1,
                addressLines,
                "",
                "",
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
                accountInfoLine1.LineNumber,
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

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string accountNumber)
        {
            var setLaw3311Flag = false;
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, accountNumber, MappingCodeType.PropertyTypeMappingCode));
                return new Tuple<string, bool>(null, false);
            }

            var rtn = mappingCode.OurCode;
            if (rtn == "P")
            {
                setLaw3311Flag = true;
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        [CanBeNull]
        private static string GetSubjurisdictionCode(DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string accountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, accountNumber, MappingCodeType.SubjurisdictionMappingCode));
                return null;
            }

            var rtn = mappingCode.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetHoldIndicator(DataloadFileFieldValue flags, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string accountNumber, ICollection<char> flagsThatMatchAny)
        {
            var codes = new List<DataloadMappingCode>();
            if (codes.Count == 0)
            {
                foreach (var flag in flags.StringValue)
                {
                    var code = holdCodeMap.TryGetMatch(flag.ToString(), flags.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
                    if (!(code is null))
                    {
                        codes.Add(code);
                        continue;
                    }

                    if (flagsThatMatchAny.Contains(flag) && holdCodeMap.IsSharedField)
                    {
                        continue;
                    }

                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(flag.ToString(), flags.LineNumber, accountNumber, MappingCodeType.HoldMappingCode));
                }
            }

            var options = codes.Select(x => x.OurCode).Where(x => !(x is null)).ToArray();
            if (!options.Any())
            {
                return null; // only ignored codes are left
            }

            var rtn = options[flags.LineNumber % options.Length]; // the mapout format only supports one hold per tax record, this gets a different hold for each tax record if there are multiple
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

        private class TaxInfo
        {
            public string TaxYear { get; set; }
            public DataloadFileFieldValue TheirSubjurisdictionCode { get; set; }
            public DataloadFileFieldValue TaxAmount { get; set; }
            public DataloadFileFieldValue DelinquentTaxPaid { get; set; }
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