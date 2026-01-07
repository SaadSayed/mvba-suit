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
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class VerifyMavsiDataloadAngular : RequestHandler<VerifyMavsiDataloadAngular.Request, DataloadMavsiVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyMavsiDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadMavsiVerifyModel Verify(string delinquentYearFile, string currentYearFile, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, delinquentYearFile);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadMavsiVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + filePath + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadMavsiVerifyModel();

            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(delinquentYearFile, currentYearFile, maxTaxYearWanted, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.Mavsi);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.Mavsi);

            model.FileName = delinquentYearFile;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.SecondaryFile = GetSecondaryFilesList();
            if (!(currentYearFile is null))
            {
                model.SecondaryFile.SelectedValue = new KeyValue(currentYearFile, currentYearFile);
            }

            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string delinquentYearFile, string currentYearFile, string maxTaxYearWanted, Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            // get info/errors from the file by trying to convert it
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, delinquentYearFile);
            var secondaryFilePath = currentYearFile is null ? null : Path.Combine(dataloadDirectory, currentYearFile);
            var convertedClientFileInfo = _mediator.Send(new ConvertMavsiToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, secondaryFilePath, maxTaxYearWanted)).Result;
            notification.Add(convertedClientFileInfo.Notification);

            var summedTotals = convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords().ToList();

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        private DropDownListModel GetSecondaryFilesList()
        {
            var files = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType == FileType.MavsiCurrent)
                .Select(x => new DataloadFileListItemModel(x))
                .ToList();
            var model = new DropDownListModel
            {
                Values = files
                    .OrderBy(x => x.Name.ToLower())
                    .Select(x => new KeyValue(x.Name, x.Name))
                    .ToList()
            };
            return model;
        }

        protected override DataloadMavsiVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadMavsiVerifyModel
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
            return Verify(request.DelinquentYearFile, request.CurrentYearFile, jurisdiction, request.MaxTaxYearWanted ?? _mediator.CurrentDateTime().GetCurrentTaxYear().ToString());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadMavsiVerifyModel>
        {
            public Request(string delinquentYearFile, string currentYearFile, string jurisdictionKey = null, string maxTaxYearWanted = null)
            {
                DelinquentYearFile = delinquentYearFile;
                CurrentYearFile = currentYearFile;
                JurisdictionKey = jurisdictionKey;
                MaxTaxYearWanted = maxTaxYearWanted;
            }

            [TsNotNull, NotNull]
            public string DelinquentYearFile { get; }
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; }
            [TsNull, CanBeNull]
            public string CurrentYearFile { get; }
        }
    }
}