using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;

using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertPAndAToMapoutFile : RequestHandler<ConvertPAndAToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IAccumailService _accumailService;
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertPAndAToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IAccumailService accumailService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _accumailService = accumailService;
        }

        private IDictionary<string, Address> PopulateAccumailedAddressLookup(Request request)
        {
            if (!request.AccumailAddressesBeforeMatching)
            {
                return new Dictionary<string, Address>(); // no work to do here
            }

            var toAccumail = new HashSet<Address>();

            // stream all the addresses to Write()
            Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, Write, new Dictionary<string, Address>());

            // accumail all the addresses and put the changed ones in a lookup
            var lookup = BuildLookup(toAccumail);
            return lookup;

            void Write(MapoutFileRecord item)
            {
                toAccumail.Add(item.MailingAddress);
            }
        }

        private IDictionary<string, Address> BuildLookup(IEnumerable<Address> toAccumail)
        {
            var lookup = new Dictionary<string, Address>();
            foreach (var group in toAccumail.InSetsOf(1000))
            {
                var addresses = group.Select(parent => parent.MapTo<AccuMailableAddress>()).ToArray();

                var accumailedAddresses = _accumailService.GetAccumailedAddresses(addresses);
                if (!accumailedAddresses.Item2.IsValid || (accumailedAddresses.Item1.All(x => !x.IsValid) && accumailedAddresses.Item1.Any(x => !string.IsNullOrEmpty(x.Street) && !string.IsNullOrEmpty(x.City) && !string.IsNullOrEmpty(x.State))))
                {
                    accumailedAddresses = _accumailService.GetAccumailedAddresses(addresses);
                    if (!accumailedAddresses.Item2.IsValid)
                    {
                        throw new Exception(accumailedAddresses.Item2.ErrorsAndWarnings);
                    }
                }

                for (var i = 0; i < group.Count; i++)
                {
                    var original = group[i];
                    if (!accumailedAddresses.Item2.IsValid)
                    {
                        continue;
                    }

                    var accumailedAddressWithDeliveryPointAndCheckDigit = accumailedAddresses.Item1[i];
                    {
                        var anyChanged = original.Street != accumailedAddressWithDeliveryPointAndCheckDigit.Street ||
                                         original.City != accumailedAddressWithDeliveryPointAndCheckDigit.City ||
                                         original.State != accumailedAddressWithDeliveryPointAndCheckDigit.State ||
                                         original.ZipCode != accumailedAddressWithDeliveryPointAndCheckDigit.ZipCode ||
                                         (!string.IsNullOrEmpty(accumailedAddressWithDeliveryPointAndCheckDigit.ZipPlus) && original.ZipPlus != accumailedAddressWithDeliveryPointAndCheckDigit.ZipPlus);
                        if (anyChanged) // accumail improved something
                        {
                            // only keep the ones that change
                            var result = accumailedAddressWithDeliveryPointAndCheckDigit.MapTo<Address>();
                            var key = original.ToString();
                            if (!lookup.ContainsKey(key))
                            {
                                lookup.Add(key, result);
                            }
                        }
                    }
                }
            }

            return lookup;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string accountInfoFile, string maxTaxYearWanted, Action<MapoutFileRecord> write, IDictionary<string, Address> accumailedAddressLookup, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
            var files = _mediator.Send(new GetPAndADataloadFiles.Request(accountInfoFile)).Result;
            var potentialTaxRecordFiles = files
                .Where(x => x.FileType == FileType.PAndATaxRecords)
                .Where(x => Path.GetFileName(x.FileName).Split('_')[0] == Path.GetFileName(accountInfoFile).Split('_')[0])
                .ToList();
            if (potentialTaxRecordFiles.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No PAndA tax record files found. Add one then reload."));
                return convertedClientFileInfo;
            }

            if (potentialTaxRecordFiles.Count != 1)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Multiple matching PAndA tax record files found for this file. Remove others then reload."));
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
            var subjurisdictionCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes);
            var ignoredSubjurisdictionCodes = jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Ignore).Select(x => x.TheirCode.ToLower()).ToHashSet();
            var propertyTypeCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes);
            var clientSharedFields = ClientSharedFields.PAndA;
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.PaidIndicatorMappingCode, clientSharedFields);
            var holdCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes, MappingCodeType.HoldMappingCode, clientSharedFields);
            var sharedFieldCodeMap = new DataloadMappingCodeGroup(clientSharedFields.CodeTypesThatComeFromTheSameClientField
                .Select(x => x.GetDataMappingCodes(jurisdictionDataloadMappingCodes))
                .SelectMany(x => x)
                .ToList());

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var useAccountNumber = new[] { "L067AD", "L067S3", "L145C4", "L145S2", "L145S4", "L196WD" }.Contains(jurisdictionCode);
            // L067AD, L067S3, L145S2, L145S4 and L196WD all use the long account number in our account field.
            // L118, L145, L081, L153AD, L157AD, L160AD, and L244 all use the parcel ID for our account number. 
            var useSixDigitSequenceNumberSuffixToAccountNumber = new[] { "L067AD", "L081", "L118", "L145", "L145C4", "L153AD", "L244" }.Contains(jurisdictionCode);
            var addSixDigitSequenceNumberSuffixToGeoNumber = new[] { "L081", "L118", "L145", "L153AD", "L244" }.Contains(jurisdictionCode);
            var defaultToAddingSuffix = new[] { "L081", "L118", "L145", "L153AD", "L244" }.Contains(jurisdictionCode);
            var appendGeoNumberToAccountNumber = new[] { "L067S3" }.Contains(jurisdictionCode); // Gorman ISD

            IDictionary<string, EnterprisePropertyAccountAndOwner> ravenAccountLookup;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<EnterprisePropertyAccount, PropertyAccountIndex>(session)
                    .Where(x => x.JurisdictionKey == jurisdictionCode);
                ravenAccountLookup = session
                    .GetAllFrom(query, uint.MaxValue)
                    .Select(x => new EnterprisePropertyAccountAndOwner
                    {
                        AccountNumber = x.AccountNumber,
                        OwnerName = x.OwnerName?.StartsWith("BLANK NAME FIELD")??true ? "" : x.OwnerName,
                        OwnerName2 = x.OwnerAddress?.CareOf,
                        OwnerAddress = x.OwnerAddress.MapTo<Address>(y => y.AddressType, y => y.CareOf), // accumailed address doesn't have these fields
                    })
                    .SelectMany(x => new[] { new { Key = x.AccountNumber, Item = x }, new { x.Key, Item = x } })
                    .ToDictionary(x => x.Key, x => x.Item);
            }

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");
            {
                var toWrite = new List<MapoutFileRecord>();

                void WriteAndClearToWrite()
                {
                    if (toWrite.Count == 0)
                    {
                        return;
                    }

                    var tempRec = toWrite.First();
                    var sequenceNumber = tempRec.AccountSequenceNumber;
                    var addSuffix = tempRec.AppendSuffix;
                    var compatibleAccountNumber = MatchAccountNumberToRaven(addSuffix, tempRec.AccountNumber, sequenceNumber, tempRec.Name1, tempRec.Name2, tempRec.MailingAddress, ravenAccountLookup, accumailedAddressLookup, convertedClientFileInfo.Notification);
                    if (compatibleAccountNumber != tempRec.AccountNumber)
                    {
                        foreach (var record in toWrite)
                        {
                            record.AccountNumber = compatibleAccountNumber;
                        }
                    }

                    MappingFileTools.Write(toWrite, maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                string GetParcelAccountOwnerLookupKeyFromAccountInfoLine(DataloadFileLine accountInfoLine)
                {
                    return accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.OwnershipSequence).StringValue +
                           accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.ParcelId).StringValue;
                }

                var ownershipFileSubType = PAndAParcelOwnershipFileDataColumn.SubType.Unknown;
                var lineNumber = 0;
                foreach (var line in _mediator.Send(new ReadLinesFromFile.Request(accountInfoFile)).Result)
                {
                    lineNumber++;
                    ownershipFileSubType = PAndAParcelOwnershipFileDataColumn.GetSubType(line);
                    if (ownershipFileSubType == PAndAParcelOwnershipFileDataColumn.SubType.Unknown)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Ownership file line " + lineNumber + " has an Unknown structure, length=" + line.Length));
                    }
                }

                if (convertedClientFileInfo.Notification.HasErrors)
                {
                    return convertedClientFileInfo;
                }

                var accountOwnerLookup = _mediator.Send(new ReadLinesFromFile.Request(accountInfoFile)).Result
                    .Select((x, i) => new DataloadFileLine(x, i, y => PAndAParcelOwnershipFileDataColumn.GetField(ownershipFileSubType, y)))
                    .Select(x => new { Line = x, Key = GetParcelAccountOwnerLookupKeyFromAccountInfoLine(x) })
                    .GroupBy(x => x.Key)
                    .ToDictionary(x => x.Key, x => x.First().Line);

                var potentialCodeLookupFiles = files
                    .Where(x => x.FileType == FileType.PAndAOwnershipCollectionCodes)
                    .ToList();

                string GetParcelAccountOwnerLookupKeyFromTaxRecordInfoLine(DataloadFileLine taxInfoLine)
                {
                    // so that owners with same parcel and account are separated when this key is used for sorting
                    return taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.OwnershipSequence).StringValue +
                           taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.ParcelId).StringValue;
                }

                string GetParcelAccountOwnerLookupKeyFromCodeInfoLine(DataloadFileLine codeInfoLine)
                {
                    return codeInfoLine.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.OwnershipSequence).StringValue +
                           codeInfoLine.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.ParcelId).StringValue;
                }

                var taxFileFirstLine = FileType.GetFirstLine(taxRecordFile.FileName);
                var taxFileSubType = PAndATaxFileDataColumn.GetSubType(taxFileFirstLine);
                if (taxFileSubType == PAndATaxFileDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (Tax Record file length has changed)."));
                    return convertedClientFileInfo;
                }

                var codeLookup = new Dictionary<string, List<DataloadFileLine>>();
                if (potentialCodeLookupFiles.Count == 1)
                {
                    codeLookup = _mediator.Send(new ReadLinesFromFile.Request(potentialCodeLookupFiles[0].FileName)).Result
                        .Select((x, i) => new DataloadFileLine(x, i, PAndAOwnershipCollectionCodeFileDataColumn.GetField))
                        .Select(x => new { Line = x, Key = GetParcelAccountOwnerLookupKeyFromCodeInfoLine(x) })
                        .GroupBy(x => x.Key)
                        .ToDictionary(x => x.Key, x => x.Select(y => y.Line).ToList());
                }

                var checkedAccountInfoLines = new HashSet<string>();
                var checkedCodeFileLines = new HashSet<string>();

                var parcelOwnerKeysSeen = new Dictionary<string, string>();
                foreach (var taxInfoLine in _mediator.Send(new ReadLinesFromFile.Request(taxRecordFile.FileName)).Result
                             .Select((x, i) => new DataloadFileLine(x, i, y => PAndATaxFileDataColumn.GetField(taxFileSubType, y)))
                             .Where(taxInfoLine => PAndATaxFileDataColumn.IsEndOfLineIndex(taxInfoLine.Length))
                             .OrderBy(GetParcelAccountOwnerLookupKeyFromTaxRecordInfoLine)
                             .ThenBy(taxInfoLine => taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.Id).StringValue)
                             .ThenBy(x => x.LineNumber))
                {
                    //					if (taxInfoLine.LineNumber < 58072)
                    //					{
                    //						continue;
                    //					}
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    {
                        var notification = PAndATaxFileDataColumn.VerifyColumns(taxFileSubType, taxInfoLine);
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
                    }

                    var theirIdStr = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.Id).StringValue.TrimStart('0');
                    var accountOwnerLookupKey = GetParcelAccountOwnerLookupKeyFromTaxRecordInfoLine(taxInfoLine);
                    var parcelId = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.ParcelId).StringValue.TrimStart('0');
                    if (!accountOwnerLookup.TryGetValue(accountOwnerLookupKey, out var accountInfoLine))
                    {
                        convertedClientFileInfo.DataloadConversionStats.TotalRecordsNotWritten++;
                        var decimalValue = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.TaxDue).GetDecimalValue(2);
                        convertedClientFileInfo.DataloadConversionStats.TotalBaseTaxNotWritten += decimalValue;
                        convertedClientFileInfo.Notification.Add(Notification.InfoFor("Parcel " + parcelId + " on line " + theirIdStr + " with base tax ($" + decimalValue + ") is not in the owner file."));
                        continue;
                    }

                    if (checkedAccountInfoLines.Add(accountOwnerLookupKey))
                    {
                        var notification = PAndAParcelOwnershipFileDataColumn.VerifyColumns(ownershipFileSubType, accountInfoLine);
                        if (!notification.IsValid)
                        {
                            if (notification.HasWarnings)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.WarningFor("Info for account " + accountOwnerLookupKey + ": " + notification.Warnings));
                            }
#if DEBUG
                            Console.Error.WriteLine("Info for account " + accountOwnerLookupKey + ": " + notification);
#endif
                            if (notification.HasErrors)
                            {
                                convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                                continue;
                            }
                        }
                    }

                    var accountNumber = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Account).StringValue;
                    var globalOwnerId = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.OwnerId).StringValue; // crosses accounts and parcels
                    var ownershipSequence = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.OwnershipSequence).StringValue.TrimStart('0');
                    var rec = new MapoutFileRecord
                    {
                        Id = taxInfoLine.LineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = useAccountNumber ? accountNumber : parcelId,
                        GeoNumber = useAccountNumber ? parcelId : accountNumber,
                        AccountSequenceNumber = ownershipSequence.PadLeft(useSixDigitSequenceNumberSuffixToAccountNumber ? 6 : 3, '0'),
                        AppendSuffix = defaultToAddingSuffix
                    };
                    if (addSixDigitSequenceNumberSuffixToGeoNumber)
                    {
                        rec.GeoNumber += ownershipSequence.PadLeft(6, '0');
                    }

                    if (appendGeoNumberToAccountNumber)
                    {
                        var isGormanSpecialCase = jurisdictionCode == "L067S3" && new[] { "6815", "10380", "14902", "15388", "18606" }.Contains(parcelId);
                        if (isGormanSpecialCase)
                        {
                            rec.AccountSequenceNumber = ownershipSequence.PadLeft(3, '0');
                            rec.AppendSuffix = true;
                        }
                        else
                        {
                            rec.AccountNumber += parcelId;
                            // ReSharper disable once PossibleNullReferenceException
                            if (rec.AccountNumber.Length > 30)
                            {
                                // ReSharper disable once PossibleNullReferenceException
                                rec.AccountNumber = rec.AccountNumber.Substring(0, 30);
                            }
                        }
                    }

                    rec.AccountNumber = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(rec.AccountNumber, jurisdictionCode);

                    var codeLookupKey = GetParcelAccountOwnerLookupKeyFromAccountInfoLine(accountInfoLine);
                    codeLookup.TryGetValue(codeLookupKey, out var codeInfoLines);

                    if (!parcelOwnerKeysSeen.ContainsKey(accountOwnerLookupKey))
                    {
                        WriteAndClearToWrite();
                        toWrite.Add(rec);
                        parcelOwnerKeysSeen.Add(accountOwnerLookupKey, globalOwnerId);
                    }
                    else
                    {
                        toWrite.Add(rec);
                    }

                    rec.TaxRollKey = parcelOwnerKeysSeen[accountOwnerLookupKey].PadLeft(6, '0');

                    rec.FileDate = sLastUpdate;
                    if (!(codeInfoLines is null))
                    {
                        if (checkedCodeFileLines.Add(codeLookupKey))
                        {
                            foreach (var codeInfoLine in codeInfoLines)
                            {
                                var notification = PAndAOwnershipCollectionCodeFileDataColumn.VerifyColumns(codeInfoLine);
                                if (notification.IsValid)
                                {
                                    continue;
                                }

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
                                }
                            }
                        }

                        var bankruptcyLine = codeInfoLines.FirstOrDefault(x => x.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.IsBankruptcy).StringValue == "Y");
                        if (!(bankruptcyLine is null))
                        {
                            rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : bankruptcyLine.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.Number).StringValue;
                        }

                        var suitLine = codeInfoLines.FirstOrDefault(x => x.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.IsSuit).StringValue == "Y" || x.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.IsJudgment).StringValue == "Y");
                        if (!(suitLine is null))
                        {
                            rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : suitLine.GetValue(PAndAOwnershipCollectionCodeFileDataColumn.FieldNames.Number).StringValue;
                        }
                    }

                    DoPostProcessing(
                        taxInfoLine,
                        rec,
                        accountInfoLine,
                        convertedClientFileInfo,
                        subjurisdictionCodeMap,
                        propertyTypeCodeMap,
                        paidIndicatorCodeMap,
                        holdCodeMap,
                        sharedFieldCodeMap,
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

        public static string MatchAccountNumberToRavenDbDefaultToNoSuffix(string recAccountNumber, string sequenceNumber, string ownerName, string ownerName2, Address recMailingAddress, IDictionary<string, EnterprisePropertyAccountAndOwner> ravenAccountLookup, IDictionary<string, Address> accumailedAddressLookup, Notification notification)
        {
            var notificationInfo = new StringBuilder();
            var origRecAccountNumberWithSequenceNumber = recAccountNumber + sequenceNumber;
            var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
            var ravenStyleRecAccountNumberWithSequenceNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber) + sequenceNumber;
            {
                // try match account number with parcel id to epaid
                if (ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceNumber))
                {
                    // doesn't matter if owner changed, we're already using both parts of the account number
                    return origRecAccountNumberWithSequenceNumber;
                }

                notificationInfo.Append("For account number " + recAccountNumber + ", ravendb does not have " + ravenStyleRecAccountNumberWithSequenceNumber + ".");
            }

            {
                // try match account number without parcel id to epaid
                if (ravenAccountLookup.TryGetValue(ravenStyleRecAccountNumber, out var ravenAccount))
                {
                    var recMailingAddressStr = recMailingAddress.ToString();
                    if (!accumailedAddressLookup.TryGetValue(recMailingAddressStr, out var accumailedAddress))
                    {
                        accumailedAddress = recMailingAddress; // accumail failed OR didn't change OR first pass OR unit test
                    }

                    var fileName1ForComparison = ownerName.Length == 0 ? "" : GetNameAlphaNumericsOnly(ownerName);
                    fileName1ForComparison = fileName1ForComparison.Length == 0 ? "BLANKNAMEFIELD" : fileName1ForComparison;
                    var fileName2ForComparison = ownerName2 is null ? "" : GetNameAlphaNumericsOnly(ownerName2);
                    var ravenName1ForComparison = GetNameAlphaNumericsOnly(ravenAccount.OwnerName);
                    ravenName1ForComparison = ravenName1ForComparison.Length == 0 ? "BLANKNAMEFIELD" : ravenName1ForComparison;
                    var ravenName2ForComparison = ravenAccount.OwnerName2 is null ? "" : GetNameAlphaNumericsOnly(ravenAccount.OwnerName2);

                    var name1MatchesName1 = fileName1ForComparison.Length > 0 && fileName1ForComparison.Equals(ravenName1ForComparison, StringComparison.CurrentCultureIgnoreCase);
                    var name1MatchesName1AndName2 = fileName1ForComparison.Length > 0 && fileName1ForComparison.Equals(ravenName1ForComparison + ravenName2ForComparison, StringComparison.CurrentCultureIgnoreCase);
                    var name1AndName2MatchesName1AndName2 = (fileName1ForComparison.Length > 0 || fileName2ForComparison.Length > 0) && (fileName1ForComparison + fileName2ForComparison).Equals(ravenName1ForComparison + ravenName2ForComparison, StringComparison.CurrentCultureIgnoreCase);

                    var fileAddressStr = Xpertdoc.Extensions.Domain.AddressExtensions.FormatUsingSeparator(accumailedAddress, " ");
                    if (!name1MatchesName1 && !name1MatchesName1AndName2 && !name1AndName2MatchesName1AndName2)
                    {
                        notificationInfo.Append(" Ravendb does have " + ravenStyleRecAccountNumber + " but ");
                        if (ownerName.Length == 0 && fileAddressStr.Length == 0)
                        {
                            notificationInfo.Append(" can't tell if it is the right account because the owner names and addresses are empty in the file and ravendb.");
                        }
                        else
                        {
                            if (ownerName.Length == 0)
                            {
                                notificationInfo.Append(" the owner names are blank in the file and ravendb");
                            }
                            else
                            {
                                notificationInfo.Append(" with owner name \"" + ravenAccount.OwnerName + " + " + (ravenAccount.OwnerName2 ?? "") + "\" instead of file owner name \"" + ownerName + " + " + (ownerName2 ?? "") + "\"");
                            }
                        }

                        notificationInfo.Append(" - will use: " + origRecAccountNumberWithSequenceNumber);

                        // either owner changed or is different parcel, use both parts
                        var item = new EnterprisePropertyAccountAndOwner
                        {
                            AccountNumber = origRecAccountNumberWithSequenceNumber,
                            OwnerName = ownerName,
                            OwnerName2 = ownerName2,
                            OwnerAddress = accumailedAddress
                        };
                        ravenAccountLookup.Add(item.Key, item);
                        if (item.Key != ravenStyleRecAccountNumber + sequenceNumber)
                        {
                            ravenAccountLookup.Add(ravenStyleRecAccountNumber + sequenceNumber, item);
                        }

                        notification.Add(Notification.InfoFor(notificationInfo.ToString()));
                        return origRecAccountNumberWithSequenceNumber;
                    }

                    // found exact match, just use it
                    return recAccountNumber;
                }

                notificationInfo.Append(" Ravendb also does not have " + ravenStyleRecAccountNumber + ".");
            }

            {
                if (!accumailedAddressLookup.TryGetValue(recMailingAddress.ToString(), out var accumailedAddress))
                {
                    accumailedAddress = recMailingAddress; // accumail failed OR first run OR unit test
                }

                // neither with nor without parcel id is in ravendb, use without
                var item = new EnterprisePropertyAccountAndOwner
                {
                    AccountNumber = recAccountNumber,
                    OwnerName = ownerName,
                    OwnerName2 = ownerName2,
                    OwnerAddress = accumailedAddress
                };
                ravenAccountLookup.Add(ravenStyleRecAccountNumber, item);
            }
            return recAccountNumber;
        }

        private static string MatchAccountNumberToRaven(bool defaultToAddSuffix, string recAccountNumber, string sequenceNumber, string ownerName, string ownerName2, Address recMailingAddress, IDictionary<string, EnterprisePropertyAccountAndOwner> ravenAccountLookup, IDictionary<string, Address> accumailedAddressLookup, Notification notification)
        {
            return defaultToAddSuffix
                ? MatchAccountNumberToRavenDbDefaultToAddSuffix(recAccountNumber, sequenceNumber, ownerName, ownerName2, recMailingAddress, ravenAccountLookup, accumailedAddressLookup, notification)
                : MatchAccountNumberToRavenDbDefaultToNoSuffix(recAccountNumber, sequenceNumber, ownerName, ownerName2, recMailingAddress, ravenAccountLookup, accumailedAddressLookup, notification);
        }

        private static string GetNameAlphaNumericsOnly(string name)
        {
            return new string(name.Where(char.IsLetterOrDigit).ToArray());
        }

        public static string MatchAccountNumberToRavenDbDefaultToAddSuffix(string recAccountNumber, string sequenceNumber, string ownerName, string ownerName2, Address recMailingAddress, IDictionary<string, EnterprisePropertyAccountAndOwner> ravenAccountLookup, IDictionary<string, Address> accumailedAddressLookup, Notification notification)
        {
            var notificationInfo = new StringBuilder();
            var origRecAccountNumberWithSequenceNumber = recAccountNumber + sequenceNumber;
            var ravenStyleRecAccountNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber);
            var ravenStyleRecAccountNumberWithSequenceNumber = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(recAccountNumber) + sequenceNumber;
            {
                // try match account number with parcel id to epaid
                if (ravenAccountLookup.ContainsKey(ravenStyleRecAccountNumberWithSequenceNumber))
                {
                    // doesn't matter if owner changed, we're already using both parts of the account number
                    return origRecAccountNumberWithSequenceNumber;
                }

                notificationInfo.Append("For account number " + recAccountNumber + ", ravendb does not have " + ravenStyleRecAccountNumberWithSequenceNumber + ".");
            }

            {
                // try match account number without parcel id to epaid
                if (ravenAccountLookup.TryGetValue(ravenStyleRecAccountNumber, out var ravenAccount))
                {
                    var recMailingAddressStr = recMailingAddress.ToString();
                    if (!accumailedAddressLookup.TryGetValue(recMailingAddressStr, out var accumailedAddress))
                    {
                        accumailedAddress = recMailingAddress; // accumail failed OR didn't change OR first pass OR unit test
                    }

                    var fileName1ForComparison = ownerName.Length == 0 ? "" : GetNameAlphaNumericsOnly(ownerName);
                    fileName1ForComparison = fileName1ForComparison.Length == 0 ? "BLANKNAMEFIELD" : fileName1ForComparison;
                    var fileName2ForComparison = ownerName2 is null ? "" : GetNameAlphaNumericsOnly(ownerName2);
                    var ravenName1ForComparison = GetNameAlphaNumericsOnly(ravenAccount.OwnerName);
                    ravenName1ForComparison = ravenName1ForComparison.Length == 0 ? "BLANKNAMEFIELD" : ravenName1ForComparison;
                    var ravenName2ForComparison = ravenAccount.OwnerName2 is null ? "" : GetNameAlphaNumericsOnly(ravenAccount.OwnerName2);

                    var name1MatchesName1 = fileName1ForComparison.Length > 0 && fileName1ForComparison.Equals(ravenName1ForComparison, StringComparison.CurrentCultureIgnoreCase);
                    var name1MatchesName1AndName2 = fileName1ForComparison.Length > 0 && fileName1ForComparison.Equals(ravenName1ForComparison + ravenName2ForComparison, StringComparison.CurrentCultureIgnoreCase);
                    var name1AndName2MatchesName1AndName2 = (fileName1ForComparison.Length > 0 || fileName2ForComparison.Length > 0) && (fileName1ForComparison + fileName2ForComparison).Equals(ravenName1ForComparison + ravenName2ForComparison, StringComparison.CurrentCultureIgnoreCase);

                    var fileAddressStr = Xpertdoc.Extensions.Domain.AddressExtensions.FormatUsingSeparator(accumailedAddress," ");
                    if (!name1MatchesName1 && !name1MatchesName1AndName2 && !name1AndName2MatchesName1AndName2)
                    {
                        notificationInfo.Append(" Ravendb does have " + ravenStyleRecAccountNumber + " but ");
                        if (ownerName.Length == 0 && fileAddressStr.Length == 0)
                        {
                            notificationInfo.Append(" can't tell if it is the right account because the owner names and addresses are empty in the file and ravendb.");
                        }
                        else
                        {
                            // bool wrote;
                            if (ownerName.Length == 0)
                            {
                                notificationInfo.Append(" the owner names are blank in the file and ravendb");
                            }
                            else
                            {
                                notificationInfo.Append(" with owner name \"" + ravenAccount.OwnerName + " + " + (ravenAccount.OwnerName2 ?? "") + "\" instead of file owner name \"" + ownerName + " + " + (ownerName2 ?? "") + "\"");
                            }
                        }

                        notificationInfo.Append(" - will use: " + origRecAccountNumberWithSequenceNumber);

                        // either owner changed or is different parcel, use both parts
                        var item = new EnterprisePropertyAccountAndOwner
                        {
                            AccountNumber = origRecAccountNumberWithSequenceNumber,
                            OwnerName = ownerName,
                            OwnerName2 = ownerName2,
                            OwnerAddress = accumailedAddress
                        };
                        ravenAccountLookup.Add(item.Key, item);
                        if (item.Key != ravenStyleRecAccountNumber + sequenceNumber)
                        {
                            ravenAccountLookup.Add(ravenStyleRecAccountNumber + sequenceNumber, item);
                        }

                        notification.Add(Notification.InfoFor(notificationInfo.ToString()));
                        return origRecAccountNumberWithSequenceNumber;
                    }

                    // found exact match, just use it
                    return recAccountNumber;
                }

                notificationInfo.Append(" Ravendb also does not have " + ravenStyleRecAccountNumber + ".");
            }

            {
                if (!accumailedAddressLookup.TryGetValue(recMailingAddress.ToString(), out var accumailedAddress))
                {
                    accumailedAddress = recMailingAddress; // accumail failed OR first run OR unit test
                }

                // neither with nor without parcel id is in ravendb, use both parts
                var item = new EnterprisePropertyAccountAndOwner
                {
                    AccountNumber = origRecAccountNumberWithSequenceNumber,
                    OwnerName = ownerName,
                    OwnerName2 = ownerName2,
                    OwnerAddress = accumailedAddress
                };

                ravenAccountLookup.Add(ravenStyleRecAccountNumber + sequenceNumber, item);
            }
            return origRecAccountNumberWithSequenceNumber;
        }

        private static void SetTaxAmounts(DataloadFileLine taxInfoLine, MapoutFileRecord rec)
        {
            rec.OriginalTax = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.TaxAmount).GetDecimalValue(2);
            rec.BaseTax = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.TaxDue).GetDecimalValue(2);
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.HoldMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static string CombineTrimmed(params string[] strings)
        {
            var result = "";
            foreach (var str in strings)
            {
                result = (result + " " + str).Trim();
            }

            return result;
        }

        private static void DoPostProcessing(DataloadFileLine taxInfoLine,
            MapoutFileRecord rec,
            DataloadFileLine accountInfoLine,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            DataloadMappingCodeGroup holdCodeMap,
            DataloadMappingCodeGroup sharedFieldCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes)
        {
            SetTaxAmounts(taxInfoLine, rec);
            var taxYear = rec.TaxYear = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.TaxYear).StringValue;
            {
                // scope local variables
                var theirSubjurisdictionCode = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.Jurisdiction);
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                rec.SubjurisdictionCode = GetSubjurisdictionCode(theirSubjurisdictionCode, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
            }
            {
                // scope local variables
                var paymentCode = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.ScheduledPayment);
                var codeMatchesAny = ConvertGdsToMapoutFile.CodeInSharedFieldMatchesAnyRule(paymentCode, sharedFieldCodeMap);

                var isTaxDeferred = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.IsTaxDeferred).StringValue;
                var isTaxExempt = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.IsExempt).StringValue;
                rec.HoldIndicator = GetHoldCode(paymentCode, isTaxDeferred, isTaxExempt, convertedClientFileInfo, holdCodeMap, rec.AccountNumber, codeMatchesAny && holdCodeMap.IsSharedField);
                rec.PaidIndicator = GetPaidIndicator(paymentCode, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber, codeMatchesAny && paidIndicatorCodeMap.IsSharedField);

                var propertyTypeCode = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.PropertyType);
                var category = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.PrimaryCategoryCode).StringValue;
                var (propertyType, flag3311) = GetPropertyTypeAnd3311Flag(propertyTypeCode, category, convertedClientFileInfo, propertyTypeCodeMap, rec.AccountNumber);
                rec.PropertyType = propertyType;
                if (!(rec.SubjurisdictionCode is null) && rec.SubjurisdictionCode != "X")
                {
                    if (!subjurisdictionCache.ContainsKey(Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode)))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Subjurisdiction " + rec.SubjurisdictionCode + " was used for account " + rec.AccountNumber + " due to a converter rule - that subjurisdiction needs to be created."));
                        subjurisdictionCache.Add(new Subjurisdiction { Key = Subjurisdiction.CreateKey(rec.JurisdictionCode, rec.SubjurisdictionCode) });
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
                var delinquencyDateStr = taxInfoLine.GetValue(PAndATaxFileDataColumn.FieldNames.DelinquentStartDate);
                var delinquencyDate = delinquencyDateStr.StringValue.Length == 0 ? (DateTime?)null : delinquencyDateStr.GetDate();
                var riResult = GetRollbackIndicator(taxYear, delinquencyDate);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            {
                rec.LegalInfo = new LegalInfo
                {
                    Block = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Block).StringValue.EmptyToNull() ?? accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.LeaseNumber).StringValue,
                    Lot = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.TractLot).StringValue.EmptyToNull() ?? accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.RRCNumber).StringValue,
                    Addition = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.AbstractSubdiv).StringValue.EmptyToNull() ?? accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.OperatorName).StringValue,
                };
                var decimalInterest = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.DecimalInterest).GetDecimalValue(6);
                rec.LegalInfo.DecimalInterest = decimalInterest;

                var mineralLeaseNumber = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.LeaseNumber);
                if (mineralLeaseNumber.StringValue.Length > 0)
                {
                    rec.LegalInfo.MineralLeaseNumber = mineralLeaseNumber.StringValue;
                }

                var mineralInterestType = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.InterestType).StringValue;
                rec.LegalInfo.TypeInterest = mineralInterestType;

                var acresStr = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Acres);
                var acresValue = rec.LegalInfo.Acres = acresStr.GetDecimalValue(4);

                var desc1 = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Legal1).StringValue;
                var desc2 = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Legal2).StringValue;
                var desc3 = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Legal3).StringValue;
                var desc4 = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Legal4).StringValue;

                var acresText = acresValue.Value.ToString("0.00#########");
                var legalDescription = CombineTrimmed(desc1, desc2, desc3, desc4);
                rec.LegalDescription = legalDescription;
                if (legalDescription.Length > 0)
                {
                    if (rec.LegalInfo.Acres > 0 && !legalDescription.Contains("ACRES " + acresText) && !legalDescription.Contains("ACRES " + acresText.TrimStart('0')))
                    {
                        rec.LegalDescription = (legalDescription + " " + acresText + " AC").Trim();
                    }
                }
                else // mineral
                {
                    rec.LegalDescription = CombineTrimmed(
                        decimalInterest.ToString(),
                        rec.LegalInfo.TypeInterest,
                        rec.LegalInfo.Addition,
                        rec.LegalInfo.Block,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.LeaseName).StringValue,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.LeaseType).StringValue,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Description1).StringValue,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Description2).StringValue,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Description3).StringValue,
                        accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Description4).StringValue,
                        rec.LegalInfo.Acres > 0 ? acresText + " AC" : ""
                    );
                }
            }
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
                accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Careof).StringValue,
                accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Street).StringValue,
                accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.StreetOverflow).StringValue,
            };
            var zipCode = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Zip5, false).StringValue.Replace("\x00", "0").Trim();
            var zipPlus = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Zip4, false).StringValue.Replace("\x00", "0").Trim();
            var city = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.City).StringValue.Replace("\x00", "").Trim();
            var state = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.State).StringValue;
            var name1 = accountInfoLine.GetValue(PAndAParcelOwnershipFileDataColumn.FieldNames.Name).StringValue;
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

        private static Tuple<string, bool> GetPropertyTypeAnd3311Flag(DataloadFileFieldValue propertyTypeCode, string category, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup propertyTypeCodeMap, string recAccountNumber)
        {
            var setLaw3311Flag = false;
            var mappingCode = propertyTypeCodeMap.TryGetMatch(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PropertyTypeMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(propertyTypeCode.StringValue, propertyTypeCode.LineNumber, recAccountNumber, MappingCodeType.PropertyTypeMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            if (rtn == "O" && category.Length >= 2 && category.Substring(0, 2) == "L2")
            {
                rtn = "P";
            }

            if (rtn == "P")
            {
                setLaw3311Flag = true;
            }

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        private static string GetSubjurisdictionCode(DataloadFileFieldValue theirSubjurisdictionCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(theirSubjurisdictionCode.StringValue, theirSubjurisdictionCode.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [NotNull]
        private static RollbackPair GetRollbackIndicator(string taxYear, DateTime? delinquencyDate)
        {
            var expectedDelinquencyDate = DateTimeExtensions.GetDelinquencyDate(int.Parse(taxYear));
            if (delinquencyDate > expectedDelinquencyDate)
            {
                return new RollbackPair("S", delinquencyDate.Value.ToString("yyyyMMdd"));
            }

            return new RollbackPair(null, null);
        }

        [CanBeNull]
        private static string GetPaidIndicator(DataloadFileFieldValue paymentCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (paymentCode.Length == 0)
            {
                return null;
            }

            var mappingCode = paidIndicatorCodeMap.TryGetMatch(paymentCode.StringValue, paymentCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(paymentCode.StringValue, paymentCode.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        [CanBeNull]
        private static string GetHoldCode(DataloadFileFieldValue code, string isTaxDeferred, string isTaxExempt, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup holdCodeMap, string recAccountNumber, bool codeMatchesAny)
        {
            if (isTaxDeferred == "Y")
            {
                return "O";
            }

            if (isTaxExempt == "Y")
            {
                return "E";
            }

            if (code.Length == 0)
            {
                return null;
            }

            var mappingCode = holdCodeMap.TryGetMatch(code.StringValue, code.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.HoldMappingCode);
            if (mappingCode is null && !codeMatchesAny)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(code.StringValue, code.LineNumber, recAccountNumber, MappingCodeType.HoldMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
        }

        protected override ConvertedClientFileInfo Handle(Request request)
        {
            var accumailedAddressLookup = PopulateAccumailedAddressLookup(request);

            if (!(request.Write is null))
            {
                return Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, request.Write, accumailedAddressLookup);
            }

            var mapoutFileColumnsInOrder = MapoutFileColumn.GetAll().OrderBy(x => x.ColumnIndex).ToList();
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request("mapout_" + request.JurisdictionCode + ".actual.txt")).Result;
            using (writer)
            {
                var result = Convert(request.JurisdictionCode, request.DataloadFileDate, request.DataFilePath, request.MaxTaxYearWanted, Write, accumailedAddressLookup, outputFilePath);
                return result;

                void Write(MapoutFileRecord item)
                {
                    MappingFileTools.Write(mapoutFileColumnsInOrder, writer, item);
                }
            }
        }

        public class EnterprisePropertyAccountAndOwner
        {
            public string AccountNumber { get; set; }
            public string RavenStyleAccountNumber => GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(AccountNumber);
            public string OwnerName { get; set; }
            public string OwnerName2 { get; set; }
            public Address OwnerAddress { get; set; }
            public int OwnerAddressHashCode => OwnerAddress.Hash;
            public string Key => GetKey(AccountNumber, OwnerName, OwnerName2);

            private static string GetKey(string accountNumber, string ownerName, string ownerName2)
            {
                return GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(accountNumber) + "\n" + ownerName.Replace(" ", "").ToLower() + "\n" + (ownerName2 is null ? "" : ownerName2.Replace(" ", "").ToLower());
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
                Action<MapoutFileRecord> write = null,
                bool accumailAddressesBeforeMatching = true)
            {
                JurisdictionCode = jurisdictionCode;
                DataloadFileDate = dataloadFileDate;
                DataFilePath = dataFilePath;
                MaxTaxYearWanted = maxTaxYearWanted;
                Write = write;
                AccumailAddressesBeforeMatching = accumailAddressesBeforeMatching;
            }

            public string JurisdictionCode { get; }
            public string DataloadFileDate { get; }
            public string DataFilePath { get; }
            public string MaxTaxYearWanted { get; }
            [CanBeNull]
            public Action<MapoutFileRecord> Write { get; }
            public bool AccumailAddressesBeforeMatching { get; }
        }
    }
}