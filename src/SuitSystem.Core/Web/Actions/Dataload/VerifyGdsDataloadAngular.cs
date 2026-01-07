using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifyGdsDataloadAngular : RequestHandler<VerifyGdsDataloadAngular.Request, DataloadGdsVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyGdsDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadGdsVerifyModel Verify(string fileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadGdsVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadGdsVerifyModel();

            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, maxTaxYearWanted, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.Gds);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.Gds);

            model.FileName = fileName;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string maxTaxYearWanted, Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            // get info/errors from the file by trying to convert it
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertGdsToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, maxTaxYearWanted, x => { })).Result;
            notification.Add(convertedClientFileInfo.Notification);

            var firstLine = FileType.GetFirstLine(filePath);
            var subType = GdsDataColumn.GetSubType(firstLine);
            if (subType == GdsDataColumn.SubType.Unknown)
            {
                convertedClientFileInfo.Notification.Add(Notification.ErrorFor("This appears to be a new file sub-type (column positions or counts have changed)."));
                return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(null, null);
            }

            // get totals from original file due to fields wanted
            var totals = new List<ConvertGdsToMapoutFile.AmountAndType>();
            var gdsDataColumns = new[] { GdsDataColumn.FieldNames.BaseTax, GdsDataColumn.FieldNames.LateRendition, GdsDataColumn.FieldNames.LateAg, GdsDataColumn.FieldNames.LateOther };

            var lineNumber = 0;
            foreach (var rawLine in _mediator.Send(new ReadLinesFromFile.Request(filePath)).Result)
            {
                lineNumber++;
                if (lineNumber == 1 && subType == GdsDataColumn.SubType.CsvStarting201909)
                {
                    continue;
                }

                if (rawLine.Length == 0)
                {
                    continue; // blank line in the middle of csv file bugz: 76367
                }

                var line = new DataloadFileLine(rawLine, lineNumber, y => GdsDataColumn.GetField(subType, y), subType == GdsDataColumn.SubType.CsvStarting201909 ? DataColumnTools.GetCsvFieldValues(rawLine) : null);
                if (!GdsDataColumn.VerifyColumns(subType, line).IsValid)
                {
                    continue;
                }

                var taxYear = line.GetValue(GdsDataColumn.FieldNames.TaxYear).StringValue;
                if (string.CompareOrdinal(taxYear, maxTaxYearWanted) > 0)
                {
                    continue;
                }

                var amountsToEmit = gdsDataColumns
                    .Select(x => new ConvertGdsToMapoutFile.AmountAndType(line.GetValue(x).GetDecimalValue(2), x))
                    .Where(x => x.AmountDue > 0)
                    .ToList();
                totals.AddRange(amountsToEmit);
            }

            var labels = new Dictionary<string, string>
            {
                { GdsDataColumn.FieldNames.BaseTax, "Base Tax" },
                { GdsDataColumn.FieldNames.LateRendition, "Late Rendition" },
                { GdsDataColumn.FieldNames.LateAg, "Late Ag" },
                { GdsDataColumn.FieldNames.LateOther, "Late Other" }
            };

            var groupedTotals = totals.GroupBy(x => x.FieldName).ToDictionary(x => x.Key, x => x.Sum(y => y.AmountDue));
            var summedTotals = new List<DataloadVerifyTotal>();
            foreach (var totalType in gdsDataColumns)
            {
                var gdsTotal = new DataloadVerifyTotal { Label = labels[totalType] };
                summedTotals.Add(gdsTotal);
                if (groupedTotals.TryGetValue(totalType, out var total))
                {
                    gdsTotal.Total = total;
                }
            }

            summedTotals.AddRange(convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords());

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        protected override DataloadGdsVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadGdsVerifyModel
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
            return Verify(request.FileName, jurisdiction, request.MaxTaxYearWanted ?? _mediator.CurrentDateTime().GetCurrentTaxYear().ToString());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadGdsVerifyModel>
        {
            public Request(string fileName, string jurisdictionKey = null, string maxTaxYearWanted = null)
            {
                FileName = fileName;
                JurisdictionKey = jurisdictionKey;
                MaxTaxYearWanted = maxTaxYearWanted;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; }
        }
    }
}