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
    public sealed class VerifyTrueAutomationDataloadAngular : RequestHandler<VerifyTrueAutomationDataloadAngular.Request, DataloadTrueAutomationVerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyTrueAutomationDataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadTrueAutomationVerifyModel Verify(string fileName, [CanBeNull] string secondaryFileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadTrueAutomationVerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadTrueAutomationVerifyModel();

            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, secondaryFileName, maxTaxYearWanted, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.TrueAutomation);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.TrueAutomation);

            model.FileName = fileName;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.SecondaryFile = GetSecondaryFilesList(fileName);
            if (!(secondaryFileName is null))
            {
                model.SecondaryFile.SelectedValue = new KeyValue(secondaryFileName, secondaryFileName);
            }

            model.Messages = notification.Messages
                .Select(VerifyAct1DataloadAngular.GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string secondaryFileName, string maxTaxYearWanted, Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            // get info/errors from the file by trying to convert it
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            var secondaryFilePath = secondaryFileName is null ? null : Path.Combine(dataloadDirectory, secondaryFileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertTrueAutomationToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), filePath, secondaryFilePath, maxTaxYearWanted)).Result;
            notification.Add(convertedClientFileInfo.Notification);

            var summedTotals = convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords().ToList();

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        private DropDownListModel GetSecondaryFilesList(string primaryFileName)
        {
            var files = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType == FileType.TrueAutomation)
                .Select(x => new DataloadFileListItemModel(x))
                .Where(x => x.Name != primaryFileName)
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

        protected override DataloadTrueAutomationVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadTrueAutomationVerifyModel
                {
                    Alert = alert
                };
            }

            Jurisdiction jurisdiction = null;
            if (!(request.Jurisdiction?.SelectedValue?.Key is null))
            {
                var (jur, _) = _mediator.TryGetJurisdictionOrAlert(request.Jurisdiction.SelectedValue.Key); // checked
                jurisdiction = jur;
            }
            return Verify(request.FileName, request.SecondaryFile?.SelectedValue?.Key, jurisdiction, request.MaxTaxYearWanted ?? _mediator.CurrentDateTime().GetCurrentTaxYear().ToString());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadTrueAutomationVerifyModel>
        {
            [TsNull, CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileName { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string MaxTaxYearWanted { get; set; }
            [TsNull, CanBeNull]
            public DropDownListRequestModelHavingSelectedValueWithKey SecondaryFile { get; set; }
        }
    }
}