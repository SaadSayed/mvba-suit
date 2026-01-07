using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Extensions;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertNetDataToMapoutFile : RequestHandler<ConvertNetDataToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertNetDataToMapoutFile(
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
            var files = _mediator.Send(new GetNetDataDataloadFiles.Request(accountInfoFile)).Result;
            if (files.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No NetData files found. Add one then reload. If you have one then the number of columns may have changed."));
                return convertedClientFileInfo;
            }

            var accountInfoFileNameOnly = Path.GetFileName(accountInfoFile);
            var potentialTaxRecordFiles = files
                .Where(x => x.FileType == FileType.NetDataTaxRecords)
                // ReSharper disable once PossibleNullReferenceException
                .Where(x => !accountInfoFileNameOnly.StartsWith(jurisdictionCode) || Path.GetFileName(x.FileName).StartsWith(jurisdictionCode))
                .ToList();
            if (potentialTaxRecordFiles.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No matching NetData tax record files found for this file. Add one then reload. If you have one then the number of columns may have changed."));
                return convertedClientFileInfo;
            }

            if (potentialTaxRecordFiles.Count != 1)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Multiple matching NetData tax record files found for this file. Try prefixing the file names with their Jurisdiction codes or remove the others, then reload."));
                return convertedClientFileInfo;
            }

            var taxRecordFile = potentialTaxRecordFiles.First();

            var businessStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressBusinessStringMatches.Request()).Result);
            var addressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressStreetStringMatches.Request()).Result);
            var commentStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCommentStringMatches.Request()).Result);
            var careOfStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressCareOfStringMatches.Request()).Result);
            var undeliverableStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressUndeliverableStringMatches.Request()).Result);
            var foreignAddressStringMatches = new StringMatchGroup(_mediator.Send(new GetDataloadAddressForeignAddressStringMatches.Request()).Result);

            var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(jurisdictionCode);
            var clientSoftwareType = ClientSharedFields.NetData;
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode.ToLower()).ToHashSet();
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSoftwareType);
            var commentCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.CommentMappingCode, clientSoftwareType);

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var checkedAccountLine = new HashSet<string>();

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
                    .Select((x, i) => new DataloadFileLine(x, i, NetDataDataColumn.GetField))
                    .Select(x => new { Line = x, Account = x.GetValue(NetDataDataColumn.FieldNames.AccountNumber).StringValue })
                    .GroupBy(x => x.Account)
                    .ToDictionary(x => x.Key, x => x.First().Line);

                var taxFileFirstLine = FileType.GetFirstLine(taxRecordFile.FileName);
                var taxFileSubType = NetDataTaxRecordDataColumn.GetSubType(taxFileFirstLine);
                if (taxFileSubType == NetDataTaxRecordDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (Tax Record file length has changed)."));
                    return convertedClientFileInfo;
                }

                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

                var accountsSeen = new Dictionary<string, int>();
                foreach (var taxInfoLine in _mediator.Send(new ReadLinesFromFile.Request(taxRecordFile.FileName)).Result.Select((x, i) => new DataloadFileLine(x, i, y => NetDataTaxRecordDataColumn.GetField(taxFileSubType, y))))
                {
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var notification = NetDataTaxRecordDataColumn.VerifyColumns(taxFileSubType, taxInfoLine);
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

                    var accountNumber = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AccountNumber).StringValue;
                    var accountInfoLine = accountLookup[accountNumber];

                    if (checkedAccountLine.Add(accountNumber))
                    {
                        notification = NetDataDataColumn.VerifyColumns(accountInfoLine);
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

                    foreach (var subjurisdictionAmounts in GetSubjurisdictionAmounts(taxInfoLine))
                    {
                        if (subjurisdictionAmounts.TheirSubjurisdictionCode.Length == 0)
                        {
                            continue;
                        }

                        foreach (var subjurisdictionCodeAmountAndType in new[] { new SubjurisdictionCodeAmountAndType(SubjurisdictionCodeAmountAndType.FieldTypes.Normal, subjurisdictionAmounts), new SubjurisdictionCodeAmountAndType(SubjurisdictionCodeAmountAndType.FieldTypes.BPP, subjurisdictionAmounts) }.Where(x => x.AmountDue != 0))
                        {
                            //						if (lineNumber < 3744)
                            //						{
                            //							continue;
                            //						}
                            var rec = new MapoutFileRecord
                            {
                                Id = taxInfoLine.LineNumber.ToString(),
                                JurisdictionCode = jurisdictionCode,
                                AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionCode),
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
                                taxInfoLine,
                                rec,
                                accountInfoLine,
                                convertedClientFileInfo,
                                subjurisdictionCodeMap,
                                propertyTypeCodeMap,
                                holdCodeMap,
                                commentCodeMap,
                                subjurisdictionCodeAmountAndType,
                                subjurisdictionCache,
                                ignoredSubjurisdictionCodes,
                                jurisdiction);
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
                    }
                }

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        private static void SetTaxAmounts(DataloadFileLine taxInfoLine, MapoutFileRecord rec, SubjurisdictionCodeAmountAndType subjurisdictionAmounts)
        {
            rec.TaxYear = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxYear).StringValue;
            rec.BaseTax = subjurisdictionAmounts.AmountDue;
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
            DataloadMappingCodeGroup commentCodeMap,
            SubjurisdictionCodeAmountAndType subjurisdictionCodeAmountAndType,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            var jurisdictionKey = rec.JurisdictionCode;
            SetTaxAmounts(taxInfoLine, rec, subjurisdictionCodeAmountAndType);
            {
                // scope local variables
                rec.TheirSubjurisdictionCode = subjurisdictionCodeAmountAndType.TheirSubjurisdictionCode;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                (rec.SubjurisdictionCode, rec.IsBpp) = GetSubjurisdictionCodeAndIsBpp(jurisdictionKey, subjurisdictionCodeAmountAndType, rec.AccountNumber, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber, taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxYear).GetIntValue());
                if (rec.SubjurisdictionCode is null || rec.SubjurisdictionCode == "X")
                {
                    return; // not a client, or is a new code
                }
            }
            {
                // scope local variables
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : accountInfoLine.GetValue(NetDataDataColumn.FieldNames.SuitNumber).StringValue;
                var optionalUseCode = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.OptionalUseCode);
                var agRollbackDate = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AgRollbackDate);
                rec.Comment = GetComment(optionalUseCode, agRollbackDate, jurisdictionKey, convertedClientFileInfo, commentCodeMap, rec.AccountNumber);

                var quarterPayFlag = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.QuarterPayFlag).StringValue;
                if (quarterPayFlag == "Q")
                {
                    rec.PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode;
                }

                var deferCode = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.DeferralCode);
                var delBankruptCode = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.BankruptcyCode).StringValue;
                var contractDate = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.ContractDate);
                rec.HoldIndicator = GetHoldIndicator(deferCode, delBankruptCode, contractDate, jurisdictionKey, convertedClientFileInfo, holdCodeMap, rec.AccountNumber);
                var rollCode = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.RollCode);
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
            {
                // scope local variables
                var delinquencyYear = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.DueDateYear, false);
                var delinquencyMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.DueDateMonth, false);
                var riResult = GetRollbackIndicator(rec.TaxYear, delinquencyYear, delinquencyMonth);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            var acres = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Acres).GetDecimalValue(3);
            rec.LegalDescription = Regex.Replace(accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Description).StringValue, @"\s{3,}", "  ") + (acres > 0 ? " " + acres.ToString("#0.000# AC") : "");
            rec.LegalInfo = new LegalInfo { Acres = acres };
        }

        private static string GetComment(DataloadFileFieldValue theirCode, DataloadFileFieldValue agRollbackDate, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup commentCodeMap, string recAccountNumber)
        {
            string rtn = null;
            if (theirCode.Length > 0)
            {
                var mappingCode = commentCodeMap.TryGetMatch(theirCode.StringValue, theirCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.CommentMappingCode);
                if (mappingCode is null)
                {
                    convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirCode.StringValue, theirCode.LineNumber, recAccountNumber, MappingCodeType.CommentMappingCode));
                }

                rtn = mappingCode?.OurCode;
            }

            if (jurisdictionKey == "L037" || jurisdictionKey == "L176")
            {
                if (agRollbackDate.StringValue.Length > 0 && agRollbackDate.StringValue != GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
                {
                    rtn = "ROLLBACK";
                }
            }

            return rtn;
        }

        private void FixAddressAndSetReturnIndicator(DataloadFileLine accountInfoLine,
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
                accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Address1).StringValue,
                accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Address2).StringValue,
                accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Address3).StringValue,
            };
            var zipCode = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.ZipCode, false).StringValue;
            var zipPlus = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.ZipCodeDash, false).StringValue + accountInfoLine.GetValue(NetDataDataColumn.FieldNames.ZipPlus, false).StringValue;
            if (zipPlus.StartsWith("-"))
            {
                zipPlus = zipPlus.Substring(1); // because sometimes they start it in the dash field
            }

            var city = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.City).StringValue.Replace("\x00", "").Trim();
            var state = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.State).StringValue;
            var name1 = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.Name).StringValue;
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
            rec.ReturnIndicator = result.IsReturn ? "Y" : GetReturnIndicator(accountInfoLine);
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        private static string GetReturnIndicator(DataloadFileLine accountInfoLine)
        {
            var undeliverableFlag = accountInfoLine.GetValue(NetDataDataColumn.FieldNames.ReturnMailCode).StringValue;
            if (undeliverableFlag == "R")
            {
                return "Y";
            }

            return "";
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var setLaw3311Flag = false;
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (rtn == "P")
            {
                setLaw3311Flag = true;
            }

            if (rtn is null)
            {
                rtn = PropertyAccountType.Unknown.DataloadFileCode;
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        private static Tuple<string, bool> GetSubjurisdictionCodeAndIsBpp(string jurisdictionKey, SubjurisdictionCodeAmountAndType subjurisdictionCodeAmountAndType, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber, int taxYear)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(subjurisdictionCodeAmountAndType.TheirSubjurisdictionCode, subjurisdictionCodeAmountAndType.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(subjurisdictionCodeAmountAndType.TheirSubjurisdictionCode, subjurisdictionCodeAmountAndType.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            if (subjurisdictionCodeAmountAndType.FieldType == SubjurisdictionCodeAmountAndType.FieldTypes.BPP)
            {
                if (taxYear < 2004)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("File has BPP taxes in tax year " + taxYear + " for account number " + recAccountNumber));
                }

                return new Tuple<string, bool>(mappingCode?.OurOtherCode, true);
            }

            var rtn = mappingCode?.OurCode;
            if (rtn is null)
            {
                return new Tuple<string, bool>(null, false);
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
                                return new Tuple<string, bool>(rtn, false);
                            default:
                                return new Tuple<string, bool>(null, false); // school districts that we don't collect
                        }
                    }

                    break;
            }

            return new Tuple<string, bool>(rtn, false);
        }

        [NotNull]
        private static RollbackPair GetRollbackIndicator(string taxYear, DataloadFileFieldValue delinquencyYear, DataloadFileFieldValue delinquencyMonth)
        {
            if (delinquencyYear.StringValue.Trim().Length == 0)
            {
                return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            var dyear = delinquencyYear.GetIntValue();
            var dmonth = delinquencyMonth.GetIntValue();

            if (dyear == 0 || ((dyear - 1).ToString() == taxYear && dmonth == 1))
            {
                return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            dmonth += 1;
            if (dmonth > 12)
            {
                dmonth = 1;
                dyear += 1;
            }

            return new RollbackPair("S", dyear + dmonth.ToString().PadLeft(2, '0') + "01");
        }

        private static string GetHoldIndicator(DataloadFileFieldValue deferCode, string delBankruptCode, DataloadFileFieldValue contractDate, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber)
        {
            if (jurisdictionKey == "L037")
            {
                if (delBankruptCode == "D")
                {
                    return "O";
                }
            }
            else if (jurisdictionKey == "L061" || jurisdictionKey == "L200")
            {
                if (contractDate.StringValue.Length > 0 && contractDate.StringValue != GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
                {
                    return "P";
                }
            }

            var mappingCode = holdCodeMap.TryGetMatch(deferCode.StringValue, deferCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(deferCode.StringValue, deferCode.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        private static IEnumerable<SubjurisdictionAmounts> GetSubjurisdictionAmounts(DataloadFileLine taxInfoLine)
        {
            // 1
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees1Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees1Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees1Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees1Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth1).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty1Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty1Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty1Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty1Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue1).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency1),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency1TaxDue).GetDecimalValue(2),
            };
            // 2
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees2Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees2Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees2Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees2Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth2).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty2Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty2Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty2Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty2Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue2).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency2),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency2TaxDue).GetDecimalValue(2),
            };
            // 3
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees3Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees3Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees3Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees3Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth3).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty3Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty3Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty3Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty3Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue3).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency3),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency3TaxDue).GetDecimalValue(2),
            };
            // 4
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees4Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees4Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees4Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees4Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth4).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty4Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty4Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty4Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty4Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue4).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency4),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency4TaxDue).GetDecimalValue(2),
            };
            // 5
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees5Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees5Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees5Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees5Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth5).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty5Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty5Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty5Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty5Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue5).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency5),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency5TaxDue).GetDecimalValue(2),
            };
            // 6
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees6Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees6Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees6Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees6Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth6).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty6Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty6Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty6Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty6Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue6).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency6),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency6TaxDue).GetDecimalValue(2),
            };
            // 7
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees7Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees7Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees7Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees7Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth7).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty7Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty7Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty7Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty7Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue7).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency7),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency7TaxDue).GetDecimalValue(2),
            };
            // 8
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees8Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees8Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees8Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees8Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth8).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty8Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty8Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty8Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty8Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue8).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency8),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency8TaxDue).GetDecimalValue(2),
            };
            // 9
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees9Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees9Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees9Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees9Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth9).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty9Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty9Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty9Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty9Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue9).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency9),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency9TaxDue).GetDecimalValue(2),
            };
            // 10
            yield return new SubjurisdictionAmounts
            {
                AttorneyFees = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees10Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees10Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees10Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFees10Number4).GetDecimalValue(2),
                },
                AttorneyFeesYearMonth = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.AttorneyFeesYearMonth10).StringValue,
                Penalty = new[]
                {
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty10Number1).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty10Number2).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty10Number3).GetDecimalValue(2),
                    taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.Penalty10Number4).GetDecimalValue(2),
                },
                RenditionPenalty = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.RenditionPenaltyDue10).GetDecimalValue(2),
                TheirSubjurisdictionCode = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency10),
                TaxDue = taxInfoLine.GetValue(NetDataTaxRecordDataColumn.FieldNames.TaxAgency10TaxDue).GetDecimalValue(2),
            };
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

        private class SubjurisdictionAmounts
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Local
            public decimal[] AttorneyFees { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Local
            public string AttorneyFeesYearMonth { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Local
            public decimal[] Penalty { get; set; }
            public decimal RenditionPenalty { get; set; }
            public DataloadFileFieldValue TheirSubjurisdictionCode { get; set; }
            public decimal TaxDue { get; set; }
        }

        private class SubjurisdictionCodeAmountAndType
        {
            public enum FieldTypes
            {
                Normal,
                BPP
            }

            public SubjurisdictionCodeAmountAndType(FieldTypes fieldType, SubjurisdictionAmounts subjurisdictionAmounts)
            {
                AmountDue = fieldType == FieldTypes.Normal ? subjurisdictionAmounts.TaxDue : subjurisdictionAmounts.RenditionPenalty;
                FieldType = fieldType;
                TheirSubjurisdictionCode = subjurisdictionAmounts.TheirSubjurisdictionCode.StringValue;
                LineNumber = subjurisdictionAmounts.TheirSubjurisdictionCode.LineNumber;
            }

            public decimal AmountDue { get; }
            public FieldTypes FieldType { get; }
            public string TheirSubjurisdictionCode { get; }
            public int LineNumber { get; }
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