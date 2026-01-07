using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifySouthwestDataDataloadAngular : RequestHandler<VerifySouthwestDataDataloadAngular.Request, DataloadSouthwestDataVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifySouthwestDataDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
            _fileSystemService = fileSystemService;
        }

        private DataloadSouthwestDataVerifyModel Verify(string fileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted, [CanBeNull] string mapYear9999To)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadSouthwestDataVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadSouthwestDataVerifyModel();
            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, maxTaxYearWanted, mapYear9999To, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.SouthwestData);

            var years = Enumerable.Range(_mediator.CurrentDateTime().Year - 2, 3).Select(x => x.ToString()).ToList();

            model.FileName = fileName;
            if (mapYear9999To is null)
            {
                mapYear9999To = maxTaxYearWanted;
            }

            model.MapYear9999To = new DropDownListModel
            {
                Values = years.Select(x => new KeyValue(x, x)).ToList(),
                SelectedValue = new KeyValue(mapYear9999To, mapYear9999To)
            };
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string maxTaxYearWanted, string mapYear9999To, Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            // get info/errors from the file by trying to convert it
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertSouthwestDataToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, maxTaxYearWanted, mapYear9999To, x => { })).Result;
            notification.Add(convertedClientFileInfo.Notification);

            // get totals from original file due to fields wanted
            var totals = new List<ConvertSouthwestDataToMapoutFile.AmountAndType>();
            var southwestDataDataColumns = new[] { SouthwestDataDataColumn.FieldNames.AmountDue, SouthwestDataDataColumn.FieldNames.LateFee };

            var firstLine = FileType.GetFirstLine(filePath);
            var subType = SouthwestDataDataColumn.GetSubType(firstLine);
            if (subType != SouthwestDataDataColumn.SubType.Unknown)
            {
                foreach (var rawLine in ConvertSouthwestDataToMapoutFile.ReadFileLines(filePath, subType, _fileSystemService, _mediator))
                {
                    var fieldValues = subType == SouthwestDataDataColumn.SubType.Csv ? DataColumnTools.GetCsvFieldValues(rawLine) : rawLine.Split('|');
                    var line = new DataloadFileLine(rawLine, 9, y => SouthwestDataDataColumn.GetField(subType, y), fieldValues);
                    if (!SouthwestDataDataColumn.VerifyColumns(line).IsValid)
                    {
                        continue;
                    }

                    var taxYear = line.GetValue(SouthwestDataDataColumn.FieldNames.TaxYear).StringValue;
                    if (taxYear == "9999" && !(mapYear9999To is null))
                    {
                        taxYear = mapYear9999To;
                    }

                    if (string.CompareOrdinal(taxYear, maxTaxYearWanted) > 0)
                    {
                        continue;
                    }

                    var amountsToEmit = new[] { new[] { SouthwestDataDataColumn.FieldNames.AmountDue, SouthwestDataDataColumn.FieldNames.Paid }, new[] { SouthwestDataDataColumn.FieldNames.LateFee, SouthwestDataDataColumn.FieldNames.LatePaid } }
                        .Select(x => new ConvertSouthwestDataToMapoutFile.AmountAndType(line.GetValue(x[0]).GetDecimalValue(0) - line.GetValue(x[1]).TryGetDecimalValue(0) ?? 0m, x[0]))
                        .Where(x => x.AmountDue > 0)
                        .ToList();
                    totals.AddRange(amountsToEmit);
                }
            }

            var labels = new Dictionary<string, string>
            {
                { SouthwestDataDataColumn.FieldNames.AmountDue, "Base Tax" },
                { SouthwestDataDataColumn.FieldNames.LateFee, "Total late rendition read" }
            };

            var groupedTotals = totals.GroupBy(x => x.FieldName).ToDictionary(x => x.Key, x => x.Sum(y => y.AmountDue));
            var summedTotals = new List<DataloadVerifyTotal>();
            foreach (var totalType in southwestDataDataColumns)
            {
                var southwestDataTotal = new DataloadVerifyTotal { Label = labels[totalType] };
                summedTotals.Add(southwestDataTotal);
                if (groupedTotals.TryGetValue(totalType, out var total))
                {
                    southwestDataTotal.Total = total;
                }
            }

            summedTotals.AddRange(convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords());

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        protected override DataloadSouthwestDataVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadSouthwestDataVerifyModel
                {
                    Alert = alert
                };
            }
            Jurisdiction jurisdiction = null;
            if (!string.IsNullOrEmpty(request.JurisdictionKey))
            {
                var (jur, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionKey); // checked
                jurisdiction = jur;
            }

            return Verify(request.FileName, jurisdiction, request.MaxTaxYearWanted ?? _mediator.CurrentDateTime().GetCurrentTaxYear().ToString(), request.MapYear9999To);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadSouthwestDataVerifyModel>
        {
            public Request(string fileName, string jurisdictionKey = null, string maxTaxYearWanted = null, string mapYear9999To = null)
            {
                FileName = fileName;
                JurisdictionKey = jurisdictionKey;
                MaxTaxYearWanted = maxTaxYearWanted;
                MapYear9999To = mapYear9999To;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MapYear9999To { get; }
        }
    }
}