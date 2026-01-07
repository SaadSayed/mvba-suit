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
    public sealed class ConvertMavsiToMapoutFile : RequestHandler<ConvertMavsiToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertMavsiToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string delinquentYearFile, [CanBeNull] string currentYearFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, string outFile = null)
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
            var clientSoftwareType = ClientSharedFields.Mavsi;
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSoftwareType);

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

                var currentTaxYear = (_mediator.CurrentDateTime().Year - 1).ToString();

                string GetAccountNumber(DataloadFileLine line)
                {
                    return line.GetValue(MavsiDelinquentDataColumn.FieldNames.RoleCode).StringValue
                           + line.GetValue(MavsiDelinquentDataColumn.FieldNames.DistributionCode).StringValue
                           + line.GetValue(MavsiDelinquentDataColumn.FieldNames.AccountNumber).StringValue;
                }

                var accountsSeen = new Dictionary<string, int>();
                foreach (var line in ReadLines(delinquentYearFile, currentYearFile)
                             .OrderBy(GetAccountNumber))
                {
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var accountNumber = GetAccountNumber(line);

                    if (line.HasField(MavsiDelinquentDataColumn.FieldNames.Year)) // some field unique to this file type
                    {
                        var notification = MavsiDelinquentDataColumn.VerifyColumns(line);
                        if (!notification.IsValid)
                        {
                            if (notification.HasWarnings)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.WarningFor("On delinquent-file line " + line.LineNumber + ": " + notification.Warnings));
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

                    if (line.HasField(MavsiCurrentDataColumn.FieldNames.FpDate)) // some field unique to this file type
                    {
                        var notification = MavsiCurrentDataColumn.VerifyColumns(line);
                        if (!notification.IsValid)
                        {
                            if (notification.HasWarnings)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.WarningFor("On current-file line " + line.LineNumber + ": " + notification.Warnings));
                            }
#if DEBUG
                            Console.Error.WriteLine("On current-file line " + line.LineNumber + ": " + notification);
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
                        Id = line.LineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionCode),
                        TaxYear = GetCurrentTaxYear(line, currentTaxYear) // current year file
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
                        line,
                        rec,
                        convertedClientFileInfo,
                        subjurisdictionCodeMap,
                        propertyTypeCodeMap,
                        paidIndicatorCodeMap,
                        jurisdiction,
                        ignoredSubjurisdictionCodes,
                        subjurisdictionCache);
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

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        private static string GetCurrentTaxYear(DataloadFileLine line, string currentTaxYear)
        {
            if (!line.HasField(MavsiDelinquentDataColumn.FieldNames.Year))
            {
                return currentTaxYear;
            }

            return line.GetValue(MavsiDelinquentDataColumn.FieldNames.Year).StringValue;
        }

        private IEnumerable<DataloadFileLine> ReadLines(string delinquentFile, string currentFile)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            if (!(delinquentFile is null))
            {
                var filePath = Path.Combine(dataloadDirectory, delinquentFile);
                var lineNumber = -1;
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(filePath)).Result)
                {
                    lineNumber++;

                    yield return new DataloadFileLine(line, lineNumber, MavsiDelinquentDataColumn.TryGetField);
                }
            }

            if (!(currentFile is null))
            {
                var secondaryFilePath = Path.Combine(dataloadDirectory, currentFile);
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(secondaryFilePath)).Result.Select((x, i) => new DataloadFileLine(x, i, MavsiCurrentDataColumn.TryGetField)))
                {
                    yield return line;
                }
            }
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static string GetLegalDescription(DataloadFileLine line)
        {
            var rtn = line.GetValue(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine1).StringValue;
            var b = line.GetValue(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine2).StringValue;
            var addressLine1 = line.GetValue(MavsiDelinquentDataColumn.FieldNames.AddressLine1).StringValue;
            if (b.Length > 0 && rtn.Length > 0)
            {
                if (rtn.Length == line.GetFieldDefinition(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine1).Length &&
                    char.IsLetter(b.First()) == char.IsLetter(rtn.Last()) && // not BOB" "123 Main Street"
                    !addressLine1.StartsWith(b))
                {
                    rtn += b;
                }
                else
                {
                    rtn += " " + b;
                }
            }

            var c = line.GetValue(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine3).StringValue;
            if (c.Length > 0 && rtn.Length > 0)
            {
                if (b.Length == line.GetFieldDefinition(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine2).Length &&
                    char.IsLetter(c.First()) == char.IsLetter(rtn.Last()) && // not BOB" "123 Main Street"
                    !addressLine1.StartsWith(c))
                {
                    rtn += c;
                }
                else
                {
                    rtn += " " + c;
                }
            }

            var d = line.GetValue(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine4).StringValue;
            if (d.Length > 0 && rtn.Length > 0)
            {
                if (c.Length == line.GetFieldDefinition(MavsiDelinquentDataColumn.FieldNames.LegalDescriptionLine3).Length &&
                    char.IsLetter(d.First()) == char.IsLetter(rtn.Last()) && // not BOB" "123 Main Street"
                    !addressLine1.StartsWith(d))
                {
                    rtn += d;
                }
                else
                {
                    rtn += " " + d;
                }
            }

            rtn = rtn.Replace("  ", " ").Trim();
            return rtn;
        }

        private static void DoPostProcessing(DataloadFileLine line,
            MapoutFileRecord rec,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            Jurisdiction jurisdiction,
            ICollection<string> ignoredSubjurisdictionCodes,
            SubjurisdictionCache subjurisdictionCache)
        {
            var taxDue = line.GetValue(MavsiDelinquentDataColumn.FieldNames.TotalOriginalTaxDue);
            rec.BaseTax = taxDue.GetDecimalValue(2);
            rec.LegalDescription = GetLegalDescription(line);
            {
                // scope local variables
                var theirSubjurisdictionCode = line.GetValue(MavsiDelinquentDataColumn.FieldNames.SubjurisdictionCode);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(theirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                if (!(rec.SubjurisdictionCode is null) && rec.SubjurisdictionCode != "X")
                {
                    if (!subjurisdictionCache.ContainsKey(Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode)))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Subjurisdiction " + rec.SubjurisdictionCode + " was used for account " + rec.AccountNumber + " due to a converter rule - that subjurisdiction needs to be created."));
                        subjurisdictionCache.Add(new Subjurisdiction { SubjurisdictionCode = rec.SubjurisdictionCode, Jurisdiction = jurisdiction });
                    }
                }
            }

            {
                // scope local variables
                var paidCode = line.GetValue(MavsiDelinquentDataColumn.FieldNames.PaidFlag);
                rec.HoldIndicator = GetPaidIndicator(paidCode, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber);
                if (paidCode.StringValue == "X")
                {
                    rec.Comment = "Full Payment";
                    rec.ReasonNotToWrite = "payment code X = Full Payment";
                }

                var partialPaidCode = line.GetValue(MavsiDelinquentDataColumn.FieldNames.PartialPayFlag);
                if (partialPaidCode.StringValue == "E")
                {
                    rec.Comment = "payment code E = Partial Payment";
                }
            }

            // only applies to delinquent years
            {
                // scope local variables
                if (line.HasField(MavsiDelinquentDataColumn.FieldNames.SuitNumber))
                {
                    var cause = line.GetValue(MavsiDelinquentDataColumn.FieldNames.SuitNumber);
                    rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : cause.StringValue;
                }
            }

            {
                // scope local variables
                var propertyTypeCode = line.GetValue(MavsiDelinquentDataColumn.FieldNames.RoleCode, false);
                rec.PropertyType = GetPropertyType(propertyTypeCode, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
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
            var name = line.GetValue(MavsiDelinquentDataColumn.FieldNames.OwnerName).StringValue;
            var addressLines = new[]
            {
                line.GetValue(MavsiDelinquentDataColumn.FieldNames.AddressLine1).StringValue,
                line.GetValue(MavsiDelinquentDataColumn.FieldNames.AddressLine2).StringValue,
            };
            var zipCode = line.GetValue(MavsiDelinquentDataColumn.FieldNames.Zip, false).StringValue;
            if (zipCode.Length == 6)
            {
                zipCode = zipCode.Substring(1, 5).Trim(); // delinquent file
            }

            var zipPlus = line.GetValue(MavsiDelinquentDataColumn.FieldNames.ZipPlus, false).StringValue;
            var city = line.GetValue(MavsiDelinquentDataColumn.FieldNames.City).StringValue.Trim();
            var state = line.GetValue(MavsiDelinquentDataColumn.FieldNames.State).StringValue;
            rec.OriginalName1 = name;

            var result = _mediator.Send(new StandardizeDataloadAddress.Request(
                name,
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
            rec.ReturnIndicator = result.IsReturn ? "Y" : "N";
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
        }

        [CanBeNull]
        private static string GetPaidIndicator(DataloadFileFieldValue paidCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber)
        {
            if (paidCode.Length == 0)
            {
                return null;
            }

            var mappingCode = paidIndicatorCodeMap.TryGetMatch(paidCode.StringValue, paidCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(paidCode.StringValue, paidCode.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;

            return rtn;
        }

        private static string GetPropertyType(DataloadFileFieldValue propertyTypeCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var propertyTypeStr = propertyTypeCode.StringValue;
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeStr, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeStr, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;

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

            return rtn;
        }

        [CanBeNull]
        private static string GetSubjurisdictionCode(DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;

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

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            if (!(request.Write is null))
            {
                return Convert(request.JurisdictionCode, request.DataloadFileDate, request.DelinquentYearFile, request.CurrentYearFile, request.MaxTaxYearWanted, request.Write);
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var result = Convert(request.JurisdictionCode, request.DataloadFileDate, request.DelinquentYearFile, request.CurrentYearFile, request.MaxTaxYearWanted, Write, outputFilePath);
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
                string delinquentYearFile,
                [CanBeNull] string currentYearFile,
                string maxTaxYearWanted,
                Action<MapoutFileRecord> write = null)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DelinquentYearFile = delinquentYearFile;
                CurrentYearFile = currentYearFile;
                MaxTaxYearWanted = maxTaxYearWanted;
                Write = write;
            }

            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DelinquentYearFile { get; }
            [CanBeNull]
            public string CurrentYearFile { get; }
            public string MaxTaxYearWanted { get; }
        }
    }
}