using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GenerateSplitAccountsFileForSpindleMediaAngular : RequestHandler<GenerateSplitAccountsFileForSpindleMediaAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateSplitAccountsFileForSpindleMediaAngular);

        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GenerateSplitAccountsFileForSpindleMediaAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert GenerateSplitsFile(string fileName, string jurisdictionKey)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var accountInfoFile = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(accountInfoFile))
            {
                return Alert.Failure("File '"+fileName+"' not found.");
            }

            var firstLine = ConvertSpindleMediaToMapoutFile.GetFirstOwnerFileLine(accountInfoFile);
            var masterFileSubType = SpindleMediaDataColumn.GetSubType(firstLine);
            if (masterFileSubType == SpindleMediaDataColumn.SubType.Unknown)
            {
                return Notification.ErrorFor("This appears to be a new file sub-type (column positions have changed).").ToAlert();
            }

            var seen = GetAllAccountsFromTheirFile(jurisdictionKey, accountInfoFile, masterFileSubType);

            var accountsWithMultipleOwners = seen
                .Where(x => x.Value.Count > 1)
                .SelectMany(x => x.Value)
                .ToList();

            var columnsInOrder = ColumnsInOrder();

            var converters = new Dictionary<string, Func<SpindleMediaSplitAccountInfo, string>>
            {
                { "Source", x => x.Source },
                { "Jurisdiction Code", x => x.JurisdictionKey },
                { "Their Account Number", x => x.TheirAccountNumber },
                { "Our Suffix", x => x.OurSuffix },
                { "Name1", x => x.Name1 },
                { "Street1", x => x.Street1 },
                { "City", x => x.City },
                { "State", x => x.State },
                { "ZipCode", x => x.Zip }
            };

            var convertersInOrder = columnsInOrder.Select(x => converters[x]).ToArray();
            var headingsDict = Enumerable.Range(0, columnsInOrder.Length)
                .ToDictionary(headingIndex => columnsInOrder[headingIndex], fieldIndex => fieldIndex);

            var toWrite = accountsWithMultipleOwners
                .OrderByDescending(x => x.TheirAccountNumber)
                .GroupBy(x => new
                {
                    x.TheirAccountNumber,
                    x.Name1
                })
                .Select(x => Merge(x.ToList()))
                .OrderBy(x => x.TheirAccountNumber);

            var records = toWrite
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();

            var outFile = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            var fileCreationDateTime = _mediator.CurrentDateTime();
            var fileDownloadInfo = new FileDownloadInfo(outFile, ReportOutputType.Csv.MimeType, "Split Account Export " + jurisdictionKey + "_" + fileCreationDateTime.DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            var file = new Tuple<FileDownloadInfo, Notification>(fileDownloadInfo, Notification.Empty);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, file.Item1, "Split Account Export")).Result;

            SpindleMediaSplitAccountInfo Merge(ICollection<SpindleMediaSplitAccountInfo> accounts)
            {
                accounts.ForEach(x => x.OurSuffix = string.IsNullOrEmpty(x.TheirAccountNumber) ? "" : x.TheirAccountNumber.Substring(x.TheirAccountNumber.Length));

                if (accounts.Count == 1)
                {
                    return accounts.First();
                }

                var theirs = accounts.First(x => x.Source != LoadSpindleMediaSplitAccountsFile.RavenSourceString);
                var ours = accounts.First(x => x.Source == LoadSpindleMediaSplitAccountsFile.RavenSourceString);
                theirs.TheirAccountNumber = ours.TheirAccountNumber;
                return theirs;
            }
        }

        private Dictionary<string, List<SpindleMediaSplitAccountInfo>> GetAllAccountsFromTheirFile(string jurisdictionKey, string accountInfoFile, SpindleMediaDataColumn.SubType masterFileSubType)
        {
            var seen = new Dictionary<string, List<SpindleMediaSplitAccountInfo>>();
            foreach (var line in ConvertSpindleMediaToMapoutFile.ReadLinesFromMasterFile(accountInfoFile, _mediator)
                         .Select((x, i) => new DataloadFileLine(ConvertSpindleMediaToMapoutFile.RemoveSpecialCharacters(x), i, y => SpindleMediaDataColumn.GetField(masterFileSubType, y))))
            {
                var accountNumber = line.GetValue(SpindleMediaDataColumn.FieldNames.AccountNumber).StringValue;
                var accountNumberWithoutPunctuation = GetDataloadTaxRecordsFromMapoutFile.CollectAlphaNumerics(accountNumber);
                if (!seen.TryGetValue(accountNumberWithoutPunctuation, out var lst))
                {
                    lst = new List<SpindleMediaSplitAccountInfo>
                    {
                        GetSplitAccountInfo(jurisdictionKey, line)
                    };
                    seen[accountNumberWithoutPunctuation] = lst;
                    continue;
                }

                var name = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerName1).StringValue ?? "";
                if (lst.Any(x => x.Name1 == name))
                {
                    continue;
                }
                lst.Add(GetSplitAccountInfo(jurisdictionKey, line));
            }

            return seen;
        }

        private static SpindleMediaSplitAccountInfo GetSplitAccountInfo(string jurisdictionKey, DataloadFileLine line)
        {
            return new SpindleMediaSplitAccountInfo
            {
                JurisdictionKey = jurisdictionKey,
                TheirAccountNumber = line.GetValue(SpindleMediaDataColumn.FieldNames.AccountNumber).StringValue,
                Name1 = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerName1).StringValue,
                Street1 = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerAddress1).StringValue,
                City = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerCity).StringValue.Trim(),
                State = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerState).StringValue,
                Zip = line.GetValue(SpindleMediaDataColumn.FieldNames.OwnerZipCode, false).StringValue.Substring(0, 5).Trim(),
                Source = line.LineNumber.ToString()
            };
        }

        public static string[] ColumnsInOrder()
        {
            var columnsInOrder = new[]
            {
                "Source",
                "Jurisdiction Code",
                "Their Account Number",
                "Our Suffix",
                "Name1",
                "Street1",
                "City",
                "State",
                "ZipCode"
            };
            return columnsInOrder;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return GenerateSplitsFile(request.FileName, request.JurisdictionKey); // jurisdictionKey checked
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string fileName, string jurisdictionKey)
            {
                FileName = fileName;
                JurisdictionKey = jurisdictionKey;
            }

            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
        }
    }

    public class SpindleMediaSplitAccountInfo
    {
        [TsNull, CanBeNull]
        public string OurSuffix;
        [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        public string JurisdictionKey { get; set; } = "";
        public string TheirAccountNumber { get; set; }
        public string Name1 { get; set; }
        public string Street1 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Source { get; set; }
    }

}