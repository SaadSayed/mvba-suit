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

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifySpindleMediaDataloadAngular : RequestHandler<VerifySpindleMediaDataloadAngular.Request, DataloadSpindleMediaVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifySpindleMediaDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadSpindleMediaVerifyModel Verify(string fileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted, [CanBeNull] string splitAccountsFileName)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadSpindleMediaVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadSpindleMediaVerifyModel();
            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, maxTaxYearWanted, splitAccountsFileName, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.SpindleMedia);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.SpindleMedia);
            notification.Add(_mediator.Send(new VerifySpindleMediaSplitAccountsFile.Request(splitAccountsFileName)).Result);

            model.FileName = fileName;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.SplitAccountsFile = _mediator.Send(new GetSpindleMediaSplitAccountsFileDropDownListAngular.Request(splitAccountsFileName)).Result;
            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string maxTaxYearWanted, [CanBeNull] string splitAccountsFileName, [NotNull] Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);

            var splitAccountsFilePath = string.IsNullOrEmpty(splitAccountsFileName) ? null : Path.Combine(dataloadDirectory, splitAccountsFileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertSpindleMediaToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, maxTaxYearWanted, splitAccountsFilePath)).Result;
            notification.Add(convertedClientFileInfo.Notification);

            var summedTotals = convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords().ToList();

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        protected override DataloadSpindleMediaVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadSpindleMediaVerifyModel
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
        public sealed class Request : IRequest<DataloadSpindleMediaVerifyModel>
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
            public string SplitAccountsFileName { get; set; }
        }
    }
}