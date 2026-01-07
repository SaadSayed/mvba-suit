using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Extensions;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class ConvertSpindleMediaToMapoutFile : RequestHandler<ConvertSpindleMediaToMapoutFile.Request, ConvertedClientFileInfo>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IAccumailService _accumailService;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertSpindleMediaToMapoutFile(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService,
            IAccumailService accumailService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
            _accumailService = accumailService;
        }

        private ConvertedClientFileInfo Convert(string jurisdictionCode, string dataloadFileDateStr, string accountInfoFile, string maxTaxYearWanted, string splitAccountsFilePath, Action<MapoutFileRecord> write, string outFile = null)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionCode);
            var convertedClientFileInfo = new ConvertedClientFileInfo { MapoutFileName = outFile };
            var files = _mediator.Send(new GetSpindleMediaDataloadFiles.Request(accountInfoFile)).Result;
            if (files.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No SpindleMedia files found. Add one then reload."));
                return convertedClientFileInfo;
            }

            // ReSharper disable once PossibleNullReferenceException
            var accountInfoFileNameOnly = Path.GetFileName(accountInfoFile);
            var potentialTaxRecordFiles = files
                .Where(x => x.FileType == FileType.SpindleMediaTaxRecords)
                // ReSharper disable once PossibleNullReferenceException
                .Where(x => !accountInfoFileNameOnly.StartsWith(jurisdictionCode) || Path.GetFileName(x.FileName).StartsWith(jurisdictionCode))
                .ToList();
            if (potentialTaxRecordFiles.Count == 0)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("No matching SpindleMedia tax record files found for this file. Add one then reload."));
                return convertedClientFileInfo;
            }

            if (potentialTaxRecordFiles.Count != 1)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Multiple matching SpindleMedia tax record files found for this file. Try prefixing the file names with their Jurisdiction codes or remove the others, then reload."));
                return convertedClientFileInfo;
            }

            var taxRecordFile = potentialTaxRecordFiles.First();

            var lineNumber = 0;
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
            var paidIndicatorCodeMap = new DataloadMappingCodeGroup(jurisdictionDataloadMappingCodes.PaidIndicatorCodes);

            var cityStateZipsList = _mediator.Send(new GetCityStateZipList.Request()).Result;
            var cityZipToStateCodeLookup = GetCityStateZipList.GetCityZipToStateLookup(cityStateZipsList);
            var zipToCityLookup = GetCityStateZipList.GetZipToCityLookup(cityStateZipsList);
            var cityToStateCodeLookup = GetCityStateZipList.GetCityToStateLookup(cityStateZipsList);

            var splitAccountCorrectionsLookup = _mediator.Send(new LoadSpindleMediaSplitAccountsFile.Request(splitAccountsFilePath)).Result;

            var checkedAccountLine = new HashSet<string>();

            var fileDate = dataloadFileDateStr.GetDate();
            var sLastUpdate = fileDate.ToString("MM/dd/yyyy");
            {
                var toWrite = new List<MapoutFileRecord>();

                var accumailedAddresses = new Dictionary<Address, Tuple<AccuMailedAddressWithDeliveryPointAndCheckDigit, Notification>>();
                var fileAccountNumberToOwnerLookup = new Dictionary<string, string>();

                void WriteAndClearToWrite()
                {
                    if (toWrite.Any())
                    {
                        if (splitAccountCorrectionsLookup.Count > 0)
                        {
                            TryAddSuffixToAccountNumber(toWrite, splitAccountCorrectionsLookup);
                        }
                        var groupedByModifiedAccountNumber = toWrite.GroupBy(x => x.AccountNumber).ToList();
                        var groupedByOwner = toWrite.GroupBy(x => x.OriginalName1).ToList();
                        var rec = toWrite.First();
                        var accountNumber = rec.AccountNumber;
                        if (groupedByModifiedAccountNumber.Count == 1 && groupedByOwner.Count > 1)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account " + accountNumber + " has multiple owners: " + groupedByOwner.Select(x => x.Key).ToArray().CombineAsEnglishSentence() + ". Download the split accounts file and provide unique suffixes for each."));
                        }

                        {
                            // check for duplicate owners and determine account number
                            var recMailingAddress = rec.MailingAddress;
                            if (!(recMailingAddress is null) && recMailingAddress.IsValid)
                            {
                                if (!accumailedAddresses.TryGetValue(recMailingAddress, out var accumailed))
                                {
                                    accumailed = _accumailService.GetAccumailedAddress(
                                        new AccuMailableAddress
                                        {
                                            Street = recMailingAddress.Street,
                                            City = recMailingAddress.City,
                                            State = recMailingAddress.State,
                                            ZipCode = recMailingAddress.ZipCode
                                        }
                                    );
                                    accumailedAddresses[recMailingAddress] = accumailed;
                                }

                                if (!accumailed.Item2.HasErrors && !(accumailed.Item1 is null))
                                {
                                    var address1 = accumailed.Item1.Street;
                                    var city = accumailed.Item1.City;
                                    var state = accumailed.Item1.State;
                                    var zip = accumailed.Item1.ZipCode;
                                    var name1 = rec.Name1;
                                    var name2 = rec.Name2;

                                    var ownerKey = GetDataloadTaxRecordsFromMapoutFile.GetOwnerKey(name1, name2, address1, city, state, zip);
                                    var errors = new List<DataloadErrorMessage>();
                                    var accountNumberWithoutPunctuation = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(rec.AccountNumber);
                                    GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithoutPunctuation.ToUpper(), errors, accountNumber, ownerKey);

                                    if (errors.Any())
                                    {
                                        // can't fix it automatically
                                        foreach (var error in errors)
                                        {
                                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + rec.AccountNumber + " -- " + error.Description));
                                        }

                                        toWrite.Clear();
                                        return;
                                    }
                                }
                            }
                        }

                    }

                    MappingFileTools.Write(toWrite, maxTaxYearWanted, write, convertedClientFileInfo.Notification, convertedClientFileInfo.DataloadConversionStats);
                    toWrite.Clear();
                }

                var firstLine = GetFirstOwnerFileLine(accountInfoFile);
                var masterFileSubType = SpindleMediaDataColumn.GetSubType(firstLine);
                if (masterFileSubType == SpindleMediaDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (Master File line length is not recognized)."));
                    return convertedClientFileInfo;
                }

                firstLine = FileType.GetFirstLine(taxRecordFile.FileName);
                var taxRecordFileSubType = SpindleMediaTaxRecordDataColumn.GetSubType(firstLine);
                if (taxRecordFileSubType == SpindleMediaTaxRecordDataColumn.SubType.Unknown)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (Receivable File line length is not recognized)."));
                    return convertedClientFileInfo;
                }

                var accountLookup = ReadLinesFromMasterFile(accountInfoFile, _mediator)
                    .Select((x, i) => new DataloadFileLine(RemoveSpecialCharacters(x), i, y => SpindleMediaDataColumn.GetField(masterFileSubType, y)))
                    .Select(x => new { Line = x, Account = x.GetValue(SpindleMediaDataColumn.FieldNames.AccountNumber).StringValue })
                    .GroupBy(x => x.Account)
                    .ToDictionary(x => x.Key, x => x.First().Line);
                var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
                subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

                var accountsSeen = new Dictionary<string, int>();
                foreach (var taxInfoLine in _mediator.Send(new ReadLinesFromFile.Request(taxRecordFile.FileName)).Result
                             .Select((x, i) => new DataloadFileLine(RemoveSpecialCharacters(x), i, y => SpindleMediaTaxRecordDataColumn.GetField(taxRecordFileSubType, y))))
                {
                    convertedClientFileInfo.DataloadConversionStats.TotalRecordsRead++;
                    var notification = SpindleMediaTaxRecordDataColumn.VerifyColumns(taxRecordFileSubType, taxInfoLine);
                    if (!notification.IsValid)
                    {
                        if (notification.HasWarnings)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.WarningFor("On receivable file line " + lineNumber + ": " + notification.Warnings));
                        }
#if DEBUG
                        Console.Error.WriteLine("On receivable file line " + lineNumber + ": " + notification);
#endif
                        if (notification.HasErrors)
                        {
                            convertedClientFileInfo.Notification.Add(Notification.ErrorFor(notification.Errors));
                            continue;
                        }
                    }

                    var accountNumber = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.AccountNumber).StringValue;
                    if (!accountLookup.TryGetValue(accountNumber, out var accountInfoLine))
                    {
                        convertedClientFileInfo.Notification.Add(Notification.WarningFor("Account number " + accountNumber + " is not in the owner file."));
                        continue;
                    }

                    if (checkedAccountLine.Add(accountNumber))
                    {
                        notification = SpindleMediaDataColumn.VerifyColumns(masterFileSubType, accountInfoLine);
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

                    lineNumber++;
                    //					if (lineNumber < 947)
                    //					{
                    //						continue;
                    //					}

                    var receivableTypeCode = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.ReceivableTypeCode).StringValue;
                    var receivableType = SpindleMediaReceivableTypeCode.GetFor(receivableTypeCode);
                    if (receivableType is null)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.WarningFor("Unrecognized Receivable Type Code '" + receivableTypeCode + "'"));
                        continue;
                    }

                    var rec = new MapoutFileRecord
                    {
                        Id = lineNumber.ToString(),
                        JurisdictionCode = jurisdictionCode,
                        AccountNumber = accountNumber,
                    };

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
                        paidIndicatorCodeMap,
                        subjurisdictionCache,
                        ignoredSubjurisdictionCodes,
                        jurisdiction);
                }

                WriteAndClearToWrite();
            }

            UpdateLastUsedDates(jurisdictionDataloadMappingCodes, fileDate);
            _ravenDbSaveService.Save(jurisdictionDataloadMappingCodes);

            return convertedClientFileInfo;
        }

        public static string RemoveSpecialCharacters(string input)
        {
            return input
                    .Replace("Â", "")
                    .Replace("Ã", "")
                    .Replace("é", " ")
                ;
        }

        private static void TryAddSuffixToAccountNumber(IReadOnlyCollection<MapoutFileRecord> toWrite, IReadOnlyDictionary<string, List<SpindleMediaSplitAccountInfo>> splitAccountsLookup)
        {
            var firstRecord = toWrite.First();
            var accountNumber = firstRecord.AccountNumber;
            if (string.IsNullOrEmpty(accountNumber) || !splitAccountsLookup.TryGetValue(accountNumber, out var accountList))
            {
                return;
            }

            // toWrite may contain tax records for different owners => split
            var recordsByOwner = toWrite.GroupBy(x => x.OriginalName1).ToDictionary(x => x.Key, x => x.ToList());

            foreach (var ownerName in recordsByOwner.Keys)
            {
                var match = accountList.FirstOrDefault(x => x.Name1 == ownerName);

                if (match?.OurSuffix is null)
                {
                    continue;
                }

                var suffix = match.OurSuffix.Trim();
                foreach (var record in recordsByOwner[ownerName])
                {
                    record.AccountNumber += suffix;
                }
            }
        }


        public static string GetFirstOwnerFileLine(string ownerFile)
        {
            return FileType.GetFirstLine(ownerFile);
        }

        public static bool HasMultipleOwners(MapoutFileRecord rec, IDictionary<string, string> ravenAccountNumberToOwnerLookup, string ownerKey, IDictionary<string, string> fileAccountNumberToOwnerLookup, List<DataloadErrorMessage> errors, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, string accountNumberWithoutPunctuation)
        {
            var accountNumberWithPunctuation = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumericsAndCertainPunctuation(rec.AccountNumber);
            if (accountNumberWithPunctuation != accountNumberWithoutPunctuation)
            {
                // has punctuation
                if (HasDuplicateRavenOwnerWithPunctuation(rec, ravenAccountNumberToOwnerLookup, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithoutPunctuation, accountNumberWithPunctuation))
                {
                    return true;
                }

                return false;
            }

            // may exist in raven without punctuation
            if (ravenAccountNumberToOwnerLookup.ContainsKey(accountNumberWithoutPunctuation))
            {
                if (HasDuplicateRavenOwnerWithoutPunctuation(rec, ravenAccountNumberToOwnerLookup, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithoutPunctuation, accountNumberWithPunctuation))
                {
                    return true;
                }

                return false;
            }

            // not in raven with or without punctuation, keep the punctuation
            if (HasDuplicateFileOwnerWithPunctuation(rec, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithPunctuation))
            {
                return true;
            }

            return false;
        }

        private static bool HasDuplicateRavenOwnerWithPunctuation(MapoutFileRecord rec, IDictionary<string, string> ravenAccountNumberToOwnerLookup, string ownerKey, IDictionary<string, string> fileAccountNumberToOwnerLookup, List<DataloadErrorMessage> errors, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, string accountNumberWithoutPunctuation, string accountNumberWithPunctuation)
        {
            if (!ravenAccountNumberToOwnerLookup.TryGetValue(accountNumberWithPunctuation, out var ravenOwnerKey))
            {
                // may exist in raven without punctuation
                if (ravenAccountNumberToOwnerLookup.ContainsKey(accountNumberWithoutPunctuation))
                {
                    if (HasDuplicateRavenOwnerWithoutPunctuation(rec, ravenAccountNumberToOwnerLookup, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithoutPunctuation, accountNumberWithPunctuation))
                    {
                        return true;
                    }

                    return false;
                }

                // not in raven with or without punctuation, keep the punctuation
                if (HasDuplicateFileOwnerWithPunctuation(rec, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithPunctuation))
                {
                    return true;
                }
                return false;
            }

            if (ownerKey == ravenOwnerKey)
            {
                // account already exists in raven WITH punctuation and owner matches, keep the punctuation
                rec.AccountNumber = accountNumberWithPunctuation;
                GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithPunctuation.ToUpper(), errors, accountNumber, ownerKey);
                if (errors.Any())
                {
                    // can't fix it automatically
                    foreach (var error in errors)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + error.Description));
                    }

                    return true;
                }

                return false;
            }

            // exists with punctuation but owner doesn't match, try without punctuation
            if (ravenAccountNumberToOwnerLookup.TryGetValue(accountNumberWithoutPunctuation, out ravenOwnerKey))
            {
                // does not exist in raven without punctuation, keep the no-punctuation version
                rec.AccountNumber = accountNumberWithoutPunctuation;
                GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithoutPunctuation.ToUpper(), errors, accountNumber, ownerKey);
                if (errors.Any())
                {
                    // can't fix it automatically
                    foreach (var error in errors)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + error.Description));
                    }

                    return true;
                }
                return false;
            }

            // exists in raven with punctuation but not without punctuation, try the no-punctuation version
            if (HasDuplicateFileOwnerWithoutPunctuation(rec, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithoutPunctuation))
            {
                return true;
            }

            return false;
        }
        private static bool HasDuplicateRavenOwnerWithoutPunctuation(MapoutFileRecord rec, IDictionary<string, string> ravenAccountNumberToOwnerLookup, string ownerKey, IDictionary<string, string> fileAccountNumberToOwnerLookup, List<DataloadErrorMessage> errors, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, string accountNumberWithoutPunctuation, string accountNumberWithPunctuation)
        {
            if (!ravenAccountNumberToOwnerLookup.TryGetValue(accountNumberWithoutPunctuation, out var ravenOwnerKey))
            {
                return false;
            }

            if (ownerKey == ravenOwnerKey)
            {
                // account already exists in raven WITHOUT punctuation, keep the no-punctuation version
                rec.AccountNumber = accountNumberWithoutPunctuation;
                GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithoutPunctuation.ToUpper(), errors, accountNumber, ownerKey);
                if (errors.Any())
                {
                    // can't fix it automatically
                    foreach (var error in errors)
                    {
                        convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + error.Description));
                    }

                    return true;
                }

                return false;
            }

            if (accountNumberWithPunctuation != accountNumberWithoutPunctuation)
            {
                // account number has punctuation, and
                // does not exist in raven WITH punctuation, but
                // does exist WITHOUT punctuation and
                // the owner is different,
                // try the with-punctuation version
                if (HasDuplicateFileOwnerWithPunctuation(rec, ownerKey, fileAccountNumberToOwnerLookup, errors, accountNumber, convertedClientFileInfo, accountNumberWithPunctuation))
                {
                    return true;
                }

                return false;
            }

            // does not have punctuation and exists in raven and the raven owner is different, set error
            convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + GetDataloadTaxRecordsFromMapoutFile.TwoOwnersHaveTheSameAccountNumberMessage + ownerKey + GetDataloadTaxRecordsFromMapoutFile.TwoOwnersVs + ravenOwnerKey));
            return true;
        }

        private static bool HasDuplicateFileOwnerWithPunctuation(MapoutFileRecord rec, string ownerKey, IDictionary<string, string> fileAccountNumberToOwnerLookup, List<DataloadErrorMessage> errors, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, string accountNumberWithPunctuation)
        {
            // keep the punctuation, if any
            rec.AccountNumber = accountNumberWithPunctuation;
            GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithPunctuation.ToUpper(), errors, accountNumber, ownerKey);
            if (errors.Any())
            {
                // can't fix it automatically
                foreach (var error in errors)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + error.Description));
                }

                return true;
            }

            return false;
        }

        private static bool HasDuplicateFileOwnerWithoutPunctuation(MapoutFileRecord rec, string ownerKey, IDictionary<string, string> fileAccountNumberToOwnerLookup, List<DataloadErrorMessage> errors, string accountNumber, ConvertedClientFileInfo convertedClientFileInfo, string accountNumberWithoutPunctuation)
        {
            // keep the punctuation, if any
            rec.AccountNumber = accountNumberWithoutPunctuation;
            GetDataloadTaxRecordsFromMapoutFile.CheckForMultipleOwners(fileAccountNumberToOwnerLookup, accountNumberWithoutPunctuation.ToUpper(), errors, accountNumber, ownerKey);
            if (errors.Any())
            {
                // can't fix it automatically
                foreach (var error in errors)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("Account: " + accountNumber + " -- " + error.Description));
                }

                return true;
            }

            return false;
        }

        public static IEnumerable<string> ReadLinesFromMasterFile(string dataFile, IMediator mediator)
        {
            var dataloadDirectory = mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, dataFile);
            string partialLine = null;
            foreach (var line in mediator.Send(new ReadLinesFromFile.Request(filePath, Encoding.UTF8)).Result)
            {
                if (!SpindleMediaDataColumn.IsEndOfLineIndex(line.Length))
                {
                    // handle embedded newline (single char) in one field by combining two lines if first is too short
                    if (partialLine is null)
                    {
                        partialLine = line;
                        continue;
                    }

                    var assembledLine = partialLine + line;
                    if (SpindleMediaDataColumn.IsEndOfLineIndex(line.Length))
                    {
                        // no lost characters
                        yield return assembledLine;
                    }

                    // one or more lost characters, assume one
                    assembledLine = partialLine + " " + line;
                    yield return assembledLine;
                    partialLine = null;
                    continue;
                }

                yield return line;
            }
        }

        private static void SetTaxAmounts(DataloadFileLine taxInfoLine, MapoutFileRecord rec)
        {
            rec.TaxYear = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.TaxYear).StringValue;
            rec.BaseTax = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.AmountDue).GetDecimalValue(0);
        }

        private static void UpdateLastUsedDates(JurisdictionDataloadMappingCodes jurisdictionDataloadMappingCodes, DateTime fileDate)
        {
            jurisdictionDataloadMappingCodes.PropertyTypeMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.SubjurisdictionMappingCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
            jurisdictionDataloadMappingCodes.PaidIndicatorCodes.Where(x => x.Used).ForEach(x => x.LastUsed = fileDate);
        }

        private static void DoPostProcessing(DataloadFileLine taxInfoLine,
            MapoutFileRecord rec,
            DataloadFileLine accountInfoLine,
            ConvertedClientFileInfo convertedClientFileInfo,
            DataloadMappingCodeGroup subjurisdictionCodeMap,
            DataloadMappingCodeGroup propertyTypeCodeMap,
            DataloadMappingCodeGroup paidIndicatorCodeMap,
            SubjurisdictionCache subjurisdictionCache,
            ICollection<string> ignoredSubjurisdictionCodes,
            Jurisdiction jurisdiction)
        {
            SetTaxAmounts(taxInfoLine, rec);
            {
                // scope local variables
                var theirSubjurisdictionCode = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.TaxUnitNumber);
                var receivableTypeCode = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.ReceivableTypeCode).StringValue;
                rec.TheirSubjurisdictionCode = theirSubjurisdictionCode.StringValue;
                rec.TheirSubjurisdictionCodeIsMarkedIgnore = ignoredSubjurisdictionCodes.Contains(rec.TheirSubjurisdictionCode);
                var subjurisdictionCodeAndIsBpp = GetSubjurisdictionCodeAndIsBpp(theirSubjurisdictionCode, receivableTypeCode, rec.TaxYear, convertedClientFileInfo, subjurisdictionCodeMap, rec.AccountNumber);
                if (subjurisdictionCodeAndIsBpp is null)
                {
                    return; // not a client, or is a new code
                }
                (rec.SubjurisdictionCode, rec.IsBpp) = subjurisdictionCodeAndIsBpp;
                if (rec.SubjurisdictionCode is null || rec.SubjurisdictionCode == "X")
                {
                    return; // not a client, or is a new code
                }
            }
            {
                // scope local variables
                rec.Cause = jurisdiction.IgnoreClientSuitCauseNumber ? null : taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.SuitNumber).StringValue;

                var sequenceTypeCode = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.SequenceTypeCode);
                rec.PaidIndicator = GetPaidIndicator(sequenceTypeCode, convertedClientFileInfo, paidIndicatorCodeMap, rec.AccountNumber);
                var judgmentDateStr = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.JudgmentDate);
                if (judgmentDateStr.StringValue.Length == 10)
                {
                    var year = judgmentDateStr.StringValue.Substring(6);
                    if (year != "9999")
                    {
                        var judgmentDate = judgmentDateStr.TryGetDate();
                        if (judgmentDate.HasValue)
                        {
                            rec.JudgmentDate = judgmentDate.Value.ToString("MM/dd/yyyy");
                        }
                    }
                }

                {
                    var streetNumber = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.StreetNumber).StringValue.TrimStart('0');
                    var streetName = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.StreetName).StringValue;
                    var situsAddress = (streetNumber + " " + streetName).Trim();
                    if (situsAddress.Length > 0 && streetName != "not on file")
                    {
                        if (streetNumber.Length == 0)
                        {
                            situsAddress = "0 " + situsAddress;
                        }

                        rec.SitusAddress = new Address { Street = situsAddress };
                    }
                }

                var deferralStartDate = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.StartDeferralDate);
                var deferralEndDate = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.EndDeferralDate);
                var statusCodes = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.AccountStatusCodes).StringValue;
                var installmentEndDate = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.InstallmentEndDate);
                rec.HoldIndicator = GetHoldIndicator(deferralStartDate, deferralEndDate, statusCodes, installmentEndDate);
                rec.Bankruptcy = jurisdiction.IgnoreClientBankruptcyCodes ? null : taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.BankruptcyNumber).StringValue;
                var rollCode = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.RollCode);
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
                var delinquencyDate = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.DelinquencyDate, false);
                var recordType = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.ReceivableTypeCode, false).StringValue;
                var sequenceType = taxInfoLine.GetValue(SpindleMediaTaxRecordDataColumn.FieldNames.SequenceTypeCode, false).StringValue;
                var riResult = GetRollbackIndicator(rec.TaxYear, delinquencyDate, recordType, sequenceType);
                rec.RollbackSupIndicator = riResult.RollbackIndicator;
                rec.RollbackSupDate = riResult.RollbackDate;
            }

            var acres = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.Acres).GetDecimalValue(0);
            rec.LegalDescription = Regex.Replace(accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.LegalDescription).StringValue, @"\s{3,}", "  ") + (acres > 0 ? " " + acres.ToString("#0.000# AC") : "");
            rec.LegalInfo = new LegalInfo { Acres = acres > 0 ? acres : (decimal?)null };
        }

        private static string GetPaidIndicator(DataloadFileFieldValue sequenceTypeCode, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup paidIndicatorCodeMap, string recAccountNumber)
        {
            var mappingCode = paidIndicatorCodeMap.TryGetMatch(sequenceTypeCode.StringValue, sequenceTypeCode.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.PaidIndicatorMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(sequenceTypeCode.StringValue, sequenceTypeCode.LineNumber, recAccountNumber, MappingCodeType.PaidIndicatorMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return rtn;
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
                accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerName2).StringValue,
                accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerAddress1).StringValue,
                accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerAddress2).StringValue,
            };
            var zipCode = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerZipCode).StringValue;
            var zipPlus = "";
            if (zipCode.Length == 9)
            {
                zipPlus = zipCode.Substring(5);
                zipCode = zipCode.Substring(0, 5);
            }

            var dashIndex = zipCode.IndexOf('-');
            if (dashIndex != -1)
            {
                zipPlus = zipCode.Substring(dashIndex + 1);
                zipCode = zipCode.Substring(0, dashIndex);
            }

            var city = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerCity).StringValue.Replace("\x00", "").Trim();
            var state = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerState).StringValue;
            var name1 = accountInfoLine.GetValue(SpindleMediaDataColumn.FieldNames.OwnerName1).StringValue;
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
            rec.ReturnIndicator = result.IsReturn ? "Y" : "";
            if (!string.IsNullOrEmpty(result.Comments))
            {
                rec.Comment = string.IsNullOrEmpty(rec.Comment) ? result.Comments : rec.Comment + "; " + result.Comments;
            }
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

            return new Tuple<string, bool>(rtn, setLaw3311Flag);
        }

        [CanBeNull]
        private static Tuple<string, bool> GetSubjurisdictionCodeAndIsBpp(DataloadFileFieldValue taxUnitNumber, string receivableTypeCode, string taxYear, ConvertedClientFileInfo convertedClientFileInfo, DataloadMappingCodeGroup subjurisdictionCodeMap, string recAccountNumber)
        {
            if (taxUnitNumber.Length == 0)
            {
                return null;
            }

            var type = SpindleMediaReceivableTypeCode.GetFor(receivableTypeCode); // known good
            if (type.Handling == SpindleMediaReceivableTypeCode.HowToHandleAmount.Abstract)
            {
                return new Tuple<string, bool>("ABS", false);
            }

            if (type.Handling == SpindleMediaReceivableTypeCode.HowToHandleAmount.Fee)
            {
                return new Tuple<string, bool>("FEE", false);
            }

            if (type.Handling == SpindleMediaReceivableTypeCode.HowToHandleAmount.Bpp)
            {
                var bppMappingCode = subjurisdictionCodeMap.TryGetMatch(taxUnitNumber.StringValue, taxUnitNumber.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
                var bppRtn = bppMappingCode?.OurOtherCode;
                var intTaxYear = int.Parse(taxYear);
                if (intTaxYear < 2004)
                {
                    convertedClientFileInfo.Notification.Add(Notification.ErrorFor("File has BPP taxes in tax year " + taxYear + " for account number " + recAccountNumber));
                }

                return new Tuple<string, bool>(bppRtn, true);
            }

            // everything else
            var mappingCode = subjurisdictionCodeMap.TryGetMatch(taxUnitNumber.StringValue, taxUnitNumber.LineNumber, convertedClientFileInfo.Notification, MappingCodeType.SubjurisdictionMappingCode);
            if (mappingCode is null)
            {
                convertedClientFileInfo.MissingCodes.Add(new ConvertedClientFileInfo.MissingCode(taxUnitNumber.StringValue, taxUnitNumber.LineNumber, recAccountNumber, MappingCodeType.SubjurisdictionMappingCode));
            }

            var rtn = mappingCode?.OurCode;
            return new Tuple<string, bool>(rtn, false);
        }

        [NotNull]
        private static RollbackPair GetRollbackIndicator(string taxYear, DataloadFileFieldValue delinquencyDate, string recordType, string sequenceType)
        {
            if (delinquencyDate.StringValue.Trim().Length == 0 || delinquencyDate.StringValue == "01/01/1900" || delinquencyDate.StringValue == "01/01/9999")
            {
                return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            if (new[] { "003", "004", "016", "018" }.Contains(recordType))
            {
                // rect is the receivable type, types 4, 3, 16. and 18 should be set to normal delinquency
                return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            var inputDate = delinquencyDate.TryGetDate();
            if (!inputDate.HasValue)
            {
                return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
            }

            // dueDate is the normal delinquency date of 02/01/year plus 1 on year
            var dueDate = new DateTime(int.Parse(taxYear) + 1, 2, 1);

            if (inputDate != dueDate)
            {
                if (new[] { "01", "02", "03" }.Equals(sequenceType))
                {
                    return new RollbackPair(null, inputDate.Value.ToString("yyyyMMdd"));
                }

                return new RollbackPair("S", inputDate.Value.ToString("yyyyMMdd"));
            }

            return new RollbackPair(null, GetDataloadTaxRecordsFromMapoutFile.EightZeroesRollbackDate);
        }

        [CanBeNull]
        private static string GetHoldIndicator(DataloadFileFieldValue deferralStartDate, DataloadFileFieldValue deferralEndDate, string statusCodes, DataloadFileFieldValue installmentEndDate)
        {
            if (deferralStartDate.StringValue.Length == 0 || deferralStartDate.StringValue == "01/01/9999" ||
                (deferralEndDate.StringValue.Length > 0 && deferralEndDate.StringValue != "01/01/9999"))
            {
            }
            else
            {
                return "O";
            }

            if (statusCodes == "INSH" || statusCodes == "INSN")
            {
                if (installmentEndDate.StringValue.Length == 0 || installmentEndDate.StringValue == "01/01/9999")
                {
                    return statusCodes == "INSH" ? "R" : "P";
                }

                if (installmentEndDate.StringValue.Length > 0 && installmentEndDate.StringValue != "01/01/9999")
                {
                    return null;
                }
            }

            return null;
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
            public Request(
                string jurisdictionCode,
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