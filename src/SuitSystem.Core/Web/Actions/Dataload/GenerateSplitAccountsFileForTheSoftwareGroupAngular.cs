using System;
using System.Collections.Generic;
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
    public sealed class GenerateSplitAccountsFileForTheSoftwareGroupAngular : RequestHandler<GenerateSplitAccountsFileForTheSoftwareGroupAngular.Request, Alert>
    {
        public const string SessionKey = nameof(GenerateSplitAccountsFileForTheSoftwareGroupAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSplitAccountsFileForTheSoftwareGroupAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert GenerateSplitsFile(string dataFile, string jurisdictionKey)
        {
            var firstLine = ConvertTheSoftwareGroupToMapoutFile.GetFirstTaxRecordLine(dataFile);
            var subType = TheSoftwareGroupDataColumn.GetSubType(firstLine);
            if (subType == TheSoftwareGroupDataColumn.SubType.Unknown)
            {
                return Notification.ErrorFor("This appears to be a new file sub-type (column positions have changed).").ToAlert();
            }

            var accountsFromTheirFile = _mediator.Send(new ReadLinesFromFile.Request(dataFile)).Result
                .Select((x, i) => new DataloadFileLine(x.Replace("é", " "), i, y => TheSoftwareGroupDataColumn.GetField(subType, y)))
                .Where(x => TheSoftwareGroupRecordType.TaxRecord.IsMatch(x.OriginalString, 0))
                .Where(line => line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue.Length > 0)
                .GroupBy(line => new
                {
                    Account = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue,
                    Name = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Name).StringValue
                })
                .Select(x => x.OrderByDescending(y => y.GetValue(TheSoftwareGroupDataColumn.FieldNames.GeoNumber).StringValue).First())
                .GroupBy(line => line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue)
                .Where(x => x.Count() > 1)
                .SelectMany(x => x)
                .Select(line => GetSplitAccountInfo(jurisdictionKey, line))
                .ToList();

            var ravenAccounts = _mediator.Send(new GetSplitAccountsForTheSoftwareGroupFromRaven.Request(jurisdictionKey)).Result;

            var columnsInOrder = ColumnsInOrder();

            var converters = new Dictionary<string, Func<TheSoftwareGroupSplitAccountInfo, string>>
            {
                { "Source", x => x.Source },
                { "Jurisdiction Code", x => x.JurisdictionKey },
                { "Their Account Number", x => x.TheirAccountNumber },
                { "Our Suffix", x => x.OurSuffix },
                { "Their Geo Number", x => x.TheirGeoNumber },
                { "Name", x => x.Name },
                { "Street", x => x.Street },
                { "City", x => x.City },
                { "State", x => x.State },
                { "ZipCode", x => x.Zip },
                { "ZipPlus", x => x.ZipPlus },
            };

            var convertersInOrder = columnsInOrder.Select(x => converters[x]).ToArray();
            var headingsDict = Enumerable.Range(0, columnsInOrder.Length)
                .ToDictionary(headingIndex => columnsInOrder[headingIndex], fieldIndex => fieldIndex);

            var toWrite = ravenAccounts
                .Concat(accountsFromTheirFile)
                .OrderByDescending(x => x.OurAccountNumber)
                .GroupBy(x => new
                {
                    x.TheirAccountNumber,
                    x.Name
                })
                .Select(x => Merge(x.ToList()))
                .OrderBy(x => x.OurAccountNumber)
                .ThenBy(x => x.TheirAccountNumber);

            var records = toWrite
                .Select(x => new Record(convertersInOrder.Select(f => f(x)), headingsDict))
                .ToList();

            var outFile = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records)).Result;

            var fileCreationDateTime = _mediator.CurrentDateTime();
            var fileDownloadInfo = new FileDownloadInfo(outFile, ReportOutputType.Csv.MimeType, "Split Account Export " + jurisdictionKey + "_" + fileCreationDateTime.DisplayAs_19760923_UNDERSCORE_211532() + ".csv");
            var file = new Tuple<FileDownloadInfo, Notification>(fileDownloadInfo,Notification.Empty);
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, file.Item1, "Split Account Export")).Result;

            TheSoftwareGroupSplitAccountInfo Merge(ICollection<TheSoftwareGroupSplitAccountInfo> accounts)
            {
                accounts.ForEach(x => x.OurSuffix = string.IsNullOrEmpty(x.OurAccountNumber) ? "" : x.OurAccountNumber.Substring(x.TheirAccountNumber.Length));

                if (accounts.Count == 1)
                {
                    return accounts.First();
                }

                var theirs = accounts.First(x => x.Source != "RAVEN");
                var ours = accounts.First(x => x.Source == "RAVEN");
                theirs.OurAccountNumber = ours.OurAccountNumber;
                return theirs;
            }
        }

        private static TheSoftwareGroupSplitAccountInfo GetSplitAccountInfo(string jurisdictionKey, DataloadFileLine line)
        {
            return new TheSoftwareGroupSplitAccountInfo
            {
                JurisdictionKey = jurisdictionKey,
                TheirAccountNumber = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.AccountNumber).StringValue,
                TheirGeoNumber = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.GeoNumber).StringValue,
                Name = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Name).StringValue,
                Street = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Address1).StringValue,
                City = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.City).StringValue.Replace("\x00", "").Trim(),
                State = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.State).StringValue,
                Zip = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Zip, false).StringValue.Replace("\x00", "0").Substring(0, 5).Trim(),
                ZipPlus = line.GetValue(TheSoftwareGroupDataColumn.FieldNames.Zip, false).StringValue.Replace("\x00", "0").Substring(6, 4).Trim(),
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
                "Their Geo Number",
                "Name",
                "Street",
                "City",
                "State",
                "ZipCode",
                "ZipPlus"
            };
            return columnsInOrder;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var dataFile = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(dataFile))
            {
                return Alert.Failure("File '" + request.FileName + "' not found.");
            }
            return GenerateSplitsFile(dataFile, request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string fileName, string jurisdictionKey)
            {
                FileName = fileName;
                JurisdictionKey = jurisdictionKey;
            }

            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
        }
    }

    public class TheSoftwareGroupSplitAccountInfo
    {
        [TsNull, CanBeNull]
        public string OurSuffix;
        [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        public string JurisdictionKey { get; set; } = "";
        public string TheirAccountNumber { get; set; }
        public string OurAccountNumber { get; set; }
        public string Name { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string ZipPlus { get; set; }
        public string Source { get; set; }
        public string TheirGeoNumber { get; set; }
    }
}