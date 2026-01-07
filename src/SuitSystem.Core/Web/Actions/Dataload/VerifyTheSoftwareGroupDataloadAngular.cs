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
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

using TheSoftwareGroupTotal = SuitSystem.Core.Web.Service.Mediator.TheSoftwareGroupTotal;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifyTheSoftwareGroupDataloadAngular : RequestHandler<VerifyTheSoftwareGroupDataloadAngular.Request, DataloadTheSoftwareGroupVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyTheSoftwareGroupDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadTheSoftwareGroupVerifyModel Verify(string fileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted, [CanBeNull] string splitAccountsFileName)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadTheSoftwareGroupVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName+"'")
                };
            }

            var notification = new Notification();
            var totals = new List<TheSoftwareGroupTotal>();
            var model = new DataloadTheSoftwareGroupVerifyModel();
            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, maxTaxYearWanted, splitAccountsFileName, bestJurisdictionMatch, notification, model);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.TheSoftwareGroup);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.TheSoftwareGroup);

            notification.Add(_mediator.Send(new VerifyTheSoftwareGroupSplitAccountsFile.Request(splitAccountsFileName)).Result);

            model.FileName = fileName;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.SplitAccountsFile = _mediator.Send(new GetTheSoftwareGroupSplitAccountsFileDropDownListAngular.Request(splitAccountsFileName)).Result;
            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<TheSoftwareGroupTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string maxTaxYearWanted, string splitAccountsFileName, Jurisdiction bestJurisdictionMatch, NotificationBase notification, DataloadTheSoftwareGroupVerifyModel model)
        {
            var moTotal = 0m;
            var isTotal = 0m;
            var recordCount = 0;

            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            var splitAccountsFilePath = string.IsNullOrEmpty(splitAccountsFileName) ? null : Path.Combine(dataloadDirectory, splitAccountsFileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertTheSoftwareGroupToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, maxTaxYearWanted, splitAccountsFilePath, UpdateTotals)).Result;
            notification.Add(convertedClientFileInfo.Notification);
            model.AdjustedTaxAmounts = convertedClientFileInfo.AdjustedTaxAmounts;
            model.PercentBaseTaxGreaterThanOriginalTax = $"{convertedClientFileInfo.PercentBaseTaxGreaterThanOriginalTax:N2}%";

            var summedTotals = new List<TheSoftwareGroupTotal>();

            var subjurisdictionTotals = _mediator.Send(new GetTheSoftwareGroupTotals.Request(filePath)).Result;
            if (subjurisdictionTotals.Item2.IsValid)
            {
                var theirGrandTotal = subjurisdictionTotals.Item1.Sum(x => x.Total);
                summedTotals.Add(
                    new TheSoftwareGroupTotal
                    {
                        Label = "TOTAL ORIGINAL LEVY ON FILE",
                        Total = theirGrandTotal,
                        IsTotal = true
                    });
            }

            summedTotals.AddRange(convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords().Select(GetTheSoftwareGroupTotal1));

            return new Tuple<List<TheSoftwareGroupTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);

            void UpdateTotals(MapoutFileRecord record)
            {
                if (record.MaintenanceOperationsTax.HasValue)
                {
                    moTotal += record.MaintenanceOperationsTax.Value;
                }

                if (record.InterestSinkingTax.HasValue)
                {
                    isTotal += record.InterestSinkingTax.Value;
                }

                recordCount++;
            }
        }

        private static TheSoftwareGroupTotal GetTheSoftwareGroupTotal1(DataloadVerifyTotal x)
        {
            return new TheSoftwareGroupTotal
            {
                Label = x.Label,
                Total = x.Total,
                IsTotal = !x.IsInt,
                IsRecordCount = x.IsInt
            };
        }

        protected override DataloadTheSoftwareGroupVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadTheSoftwareGroupVerifyModel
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
            return Verify(request.FileName, jurisdiction, request.MaxTaxYearWanted ?? _mediator.CurrentDateTime().GetCurrentTaxYear().ToString(), request.SplitAccountsFileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadTheSoftwareGroupVerifyModel>
        {
            public Request(string fileName, string jurisdictionKey = null, string maxTaxYearWanted = null, string splitAccountsFileName = null)
            {
                FileName = fileName;
                JurisdictionKey = jurisdictionKey;
                MaxTaxYearWanted = maxTaxYearWanted;
                SplitAccountsFileName = splitAccountsFileName;
            }
            [TsNotNull, NotNull]
            public string FileName { get; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; }
            [TsNull, CanBeNull]
            public string SplitAccountsFileName { get; }
        }
    }
}