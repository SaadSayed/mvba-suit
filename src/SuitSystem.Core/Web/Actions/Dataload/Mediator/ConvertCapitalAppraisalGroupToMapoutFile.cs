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
    public sealed class ConvertCapitalAppraisalGroupToMapoutFile : RequestHandler<ConvertCapitalAppraisalGroupToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertCapitalAppraisalGroupToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string ownerFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
            var files = _mediator.Send(new GetCapitalAppraisalDataloadFiles.Request(ownerFile)).Result;
            if (files.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No Capital Appreciation Group files found. Add one then reload."));
                return convertedClientFileInfo;
            }

            var matches = files.Where(x => x.FileType == FileType.CapitalAppraisalGroupTaxRecords).ToList();
            if (matches.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No matching Capital Appreciation Group tax record files found for this file. Add one then reload."));
                return convertedClientFileInfo;
            }

            if (matches.Count != 1)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Multiple matching Capital Appreciation Group tax record files found for this file. Remove others then reload."));
                return convertedClientFileInfo;
            }

            var taxRecordFile = matches.First();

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

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var checkedAccountLine = new HashSet<string>();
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

                var accountLookup = _mediator.Send(new ReadLinesFromFile.Request(ownerFile)).Result
                    .Select((x, i) => new DataloadFileLine(x, i, CapitalAppraisalGroupDataColumn.GetField))
                    .Select(x => new { Line = x, Account = x.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.AccountNumber).StringValue })
                    .GroupBy(x => x.Account)
                    .ToDictionary(x => x.Key, x => x.First().Line);

                var accountsSeen = new Dictionary<string, int>();
                foreach (var taxInfoLine in _mediator.Send(new ReadLinesFromFile.Request(taxRecordFile.FileName)).Result.Select((x, i) => new DataloadFileLine(x, i, CapitalAppraisalGroupTaxRecordDataColumn.GetField)))
                {
//					if (taxInfoLine.LineNumber < 212011)
//					{
//						continue;
//					}
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var notification = CapitalAppraisalGroupTaxRecordDataColumn.VerifyColumns(taxInfoLine);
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

                    var accountKey = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.AccountKey).StringValue;
                    if (!accountLookup.TryGetValue(accountKey, out var accountInfoLine))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account file does not contain account "+accountKey));
                        continue;
                    }

                    if (checkedAccountLine.Add(accountKey))
                    {
                        notification = CapitalAppraisalGroupDataColumn.VerifyColumns(accountInfoLine);
                        if (!notification.IsValid)
                        {
                            if (notification.HasWarnings)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.WarningFor("Info for account " + accountKey + ": " + notification.Warnings));
                            }
#if DEBUG
                            Console.Error.WriteLine("Info for account " + accountKey + ": " + notification);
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
                        AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.AccountCrossRef).StringValue, jurisdictionCode),
                        GeoNumber = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.AccountNumber).StringValue,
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

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        private static void SetTaxAmounts(DataloadFileLine taxInfoLine, MapoutFileRecord rec)
        {
            rec.TaxYear = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.TaxYear).StringValue;
            rec.BaseTax = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.RemainingAmountDue).GetDecimalValue(2);
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static void DoPostProcessing(DataloadFileLine taxInfoLine,
            MapoutFileRecord rec,
            DataloadFileLine accountInfoLine,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            var jurisdictionKey = rec.JurisdictionCode;
            SetTaxAmounts(taxInfoLine, rec);
            var taxYear = rec.TaxYear;
            {
                // scope local variables
                var theirSubjurisdictionCode = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(jurisdictionKey, theirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                var taxDeferType = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.TaxDeferType).StringValue;
                var payoutDate = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.PayoutBeginDate).StringValue;
                rec.HoldIndicator = GetHoldIndicator(taxDeferType, payoutDate);
                var tranType = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.TransactionType).StringValue;
                rec.PaidIndicator = GetPaidIndicator(tranType);
                var causeKey = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.CauseKey).StringValue;
                var causeNumber = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.CauseCrossRef).StringValue;
                var causeDesc = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.CauseDesc).StringValue;
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : GetCause(causeKey, causeNumber, causeDesc, jurisdictionKey);
                var bankruptcyFlag = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.BankruptcyFlag).StringValue;
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : GetBankruptcyCode(bankruptcyFlag);
                var propertyTypeCode = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.PropertyType);
                var mortgageCode = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.MortgageCompanyCode).StringValue;
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(propertyTypeCode, mortgageCode, jurisdictionKey, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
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
                var delinquencyDate = taxInfoLine.GetValue(CapitalAppraisalGroupTaxRecordDataColumn.FieldNames.DelinquencyDate).GetDate();
                var riResult = GetRollbackIndicator(taxYear, delinquencyDate);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            {
                var desc1 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal1);
                var desc2 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal2);
                var desc3 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal3);
                var desc4 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal4);
                var desc5 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal5);
                var desc6 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Legal6);
                rec.LegalDescription = (((((desc1 + " " + desc2).Trim() + " " + desc3).Trim() + " " + desc4).Trim() + " " + desc5).Trim() + " " + desc6).Trim();
                if (jurisdictionKey == "L019C2")
                {
                    rec.LegalDescription = "Owner# " + accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.OwnerKey) + " " + rec.LegalDescription;
                }
            }
        }

        [CanBeNull]
        private static string GetCause(string causeKey, string causeNumber, string causeDesc, string jurisdictionKey)
        {
            switch (jurisdictionKey)
            {
                case "L019C2":
                    return causeNumber;
                case "L100":
                case "L223AD":
                    causeDesc = causeDesc.Replace("#", "").Replace("SEE NOTES", "").Trim();
                    return causeDesc;
            }

            if (causeKey == GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
            {
                return null;
            }

            return causeKey.Replace("#", "");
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
                accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.OwnerName2).StringValue,
                accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.OwnerNameDba).StringValue,
                accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Address1).StringValue,
                accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Address2).StringValue,
                accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Address3).StringValue,
            };
            var untrimmedValue = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.PostalCode, false).StringValue.Replace("\x00", "0");
            var zipCode = untrimmedValue.Substring(0, 5).Trim();
            var zipPlus = untrimmedValue.Substring(5, 5).Trim().TrimStart('-');
            var city = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.City).StringValue.Replace("\x00", "").Trim();
            var state = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.State).StringValue;
            var name1 = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.OwnerName1).StringValue;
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

        [CanBeNull]
        private static string GetBankruptcyCode(string bankruptcyFlag)
        {
            if (bankruptcyFlag == "T") // true
            {
                return "BANKRUPTCY";
            }

            return null;
        }

        [CanBeNull]
        private static string GetPaidIndicator(string tranType)
        {
            if (tranType.Length == 0)
            {
                return null;
            }

            switch (tranType)
            {
                case "FULL":
                    return null;
                // ReSharper disable once StringLiteralTypo
                case "QTLY":
                    return "Q";
                case "HALF":
                    return "H";
                default:
                    return null;
            }
        }

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, string mortgageCode, string jurisdictionKey, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            if (propertyTypeCode.Length == 0)
            {
                return new Tuple<string, bool>("U", false);
            }

            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (string.IsNullOrEmpty(rtn))
            {
                return new Tuple<string, bool>("U", false);
            }

            var setLaw3311Flag = false;
            switch (jurisdictionKey)
            {
                case "L019C2":

                    if (rtn == "P")
                    {
                        setLaw3311Flag = true;
                        if (mortgageCode == "8888")
                        {
                            return new Tuple<string, bool>("X", true);
                        }
                    }

                    break;
                case "L223AD":
                    setLaw3311Flag = rtn == "P";
                    break;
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

            switch (jurisdictionKey)
            {
                case "L019C2":
                    if (theirSubjurisdictionCode.Length == 0 || rtn == "X")
                    {
                        rtn = "CAD";
                    }

                    break;
                case "L100":
                    if (theirSubjurisdictionCode.Length == 0 || rtn == "X")
                    {
                        rtn = "000";
                    }

                    break;
                case "L223AD":
                    if (theirSubjurisdictionCode.Length == 0 || rtn == "X")
                    {
                        rtn = "CAD";
                    }

                    break;
            }

            return rtn;
        }

        [NotNull]
        private static RollbackPair GetRollbackIndicator(string taxYear, DateTime delinquencyDate)
        {
            var expectedDelinquencyDate = DateTimeExtensions.GetDelinquencyDate(int.Parse(taxYear));
            if (delinquencyDate > expectedDelinquencyDate)
            {
                return new RollbackPair("S", delinquencyDate.ToString("yyyyMMdd"));
            }

            return new RollbackPair(null, null);
        }

        private static string GetHoldIndicator(string taxDeferType, string payoutDate)
        {
            // ReSharper disable once StringLiteralTypo
            if (taxDeferType == "DEFR")
            {
                return "O";
            }

            if (payoutDate != GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate)
            {
                return "R";
            }

            return "";
        }

        private static string GetReturnIndicator(DataloadFileLine accountInfoLine)
        {
            var undeliverableFlag = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.Uncollectable).StringValue;
            if (undeliverableFlag.StartsWith("Y"))
            {
                return "Y";
            }

            var hold = accountInfoLine.GetValue(CapitalAppraisalGroupDataColumn.FieldNames.HoldMailFlag).StringValue;
            if (hold == "T")
            {
                return "Y";
            }

            return "";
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