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
    public sealed class VerifyAct1DataloadAngular : RequestHandler<VerifyAct1DataloadAngular.Request, DataloadAct1VerifyModel>
    {
        private readonly IDataloadVerifyMappingTools _dataloadVerifyMappingTools;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public VerifyAct1DataloadAngular(
            IMediator mediator,
            IDataloadVerifyMappingTools dataloadVerifyMappingTools)
        {
            _mediator = mediator;
            _dataloadVerifyMappingTools = dataloadVerifyMappingTools;
        }

        private DataloadAct1VerifyModel Verify(string fileName, [CanBeNull] Jurisdiction bestJurisdictionMatch, string maxTaxYearWanted)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            if (!_mediator.FileExists(filePath))
            {
                return new DataloadAct1VerifyModel
                {
                    Alert = Alert.Failure("Cannot find dataload file '" + fileName + "'")
                };
            }

            var notification = new Notification();
            var totals = new List<DataloadVerifyTotal>();
            var model = new DataloadAct1VerifyModel();
            if (!(bestJurisdictionMatch is null))
            {
                List<ConvertedClientFileInfo.MissingCode> missingCodes;
                (totals, missingCodes) = GetTotalsAndCodes(fileName, maxTaxYearWanted, bestJurisdictionMatch, notification);

                var jurisdictionDataloadMappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(bestJurisdictionMatch.Key);
                _dataloadVerifyMappingTools.MapMissingSubjurisdictionCodes(jurisdictionDataloadMappingCodes, missingCodes, model, bestJurisdictionMatch);
                _dataloadVerifyMappingTools.MapMissingPropertyTypeCodes(jurisdictionDataloadMappingCodes, missingCodes, model);

                _dataloadVerifyMappingTools.MapMissingOtherCodes(jurisdictionDataloadMappingCodes, missingCodes, model, ClientSharedFields.Act1);
            }

            _dataloadVerifyMappingTools.PopulateCommonModelFields(model, bestJurisdictionMatch, ClientSoftwareType.Act1);

            model.FileName = fileName;
            model.MaxTaxYearWanted = maxTaxYearWanted;
            model.Messages = notification.Messages
                .Select(GetDataloadPreVerifyResultItemModel)
                .ToList();
            model.Totals = totals;
            return model;
        }

        internal static DataloadPreVerifyResultItemModel GetDataloadPreVerifyResultItemModel(NotificationMessage x)
        {
            return new DataloadPreVerifyResultItemModel
            {
                Message = x.Message,
                Severity = x.Severity.ToString()
            };
        }

        private Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>> GetTotalsAndCodes(string fileName, string maxTaxYearWanted, Jurisdiction bestJurisdictionMatch, NotificationBase notification)
        {
            // get info/errors from the file by trying to convert it
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var accountInfoFile = Path.Combine(dataloadDirectory, fileName);
            var convertedClientFileInfo = _mediator.Send(new ConvertAct1ToMapoutFile.Request(bestJurisdictionMatch.JurisdictionCode, _mediator.CurrentDateTime().ToString(), accountInfoFile, maxTaxYearWanted, x => { })).Result;
            notification.Add(convertedClientFileInfo.Notification);

            var potentialTaxRecordFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result.Where(x => x.FileType == FileType.Act1TaxRecords).ToList();
            if (potentialTaxRecordFiles.Count == 0)
            {
                return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(new List<DataloadVerifyTotal>(), new List<ConvertedClientFileInfo.MissingCode>());
            }

            var expectedFileExtension = Path.GetExtension(accountInfoFile);
            var matches = potentialTaxRecordFiles.Where(x => Path.GetExtension(x.FileName) == expectedFileExtension).ToList();
            if (matches.Count == 0)
            {
                return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(new List<DataloadVerifyTotal>(), new List<ConvertedClientFileInfo.MissingCode>());
            }

            if (matches.Count != 1)
            {
                return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(new List<DataloadVerifyTotal>(), new List<ConvertedClientFileInfo.MissingCode>());
            }

            var summedTotals = convertedClientFileInfo.DataloadConversionStats.GetTotalsRecords().ToList();

            return new Tuple<List<DataloadVerifyTotal>, List<ConvertedClientFileInfo.MissingCode>>(summedTotals, convertedClientFileInfo.MissingCodes);
        }

        protected override DataloadAct1VerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadAct1VerifyModel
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
        public sealed class Request : IRequest<DataloadAct1VerifyModel>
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