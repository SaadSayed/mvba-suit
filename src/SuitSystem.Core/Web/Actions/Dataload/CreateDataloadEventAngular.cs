using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class CreateDataloadEventAngular : RequestHandler<CreateDataloadEventAngular.Request, DataloadVerifyModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateDataloadEventAngular(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private DataloadVerifyModel Create(Jurisdiction jurisdiction, Request request)
        {
            var dataloadVerifyModel = request.MapTo<DataloadVerifyModel>();
            if (!string.IsNullOrEmpty(request.DataloadEventKey))
            {
                return dataloadVerifyModel;
            }

            var mapoutFileDir = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var mapoutFilePath = Path.Combine(mapoutFileDir, request.FileName);
            if (!_mediator.FileExists(mapoutFilePath))
            {
                dataloadVerifyModel.Alert = Alert.Failure("Could not find file " + request.FileName);
                return dataloadVerifyModel;
            }

            var dataloadFileDate = request.DataloadFileDate.GetDate(); // checked

            var currentDate = _mediator.CurrentDate();
            if (dataloadFileDate.Year > currentDate.Year)
            {
                // min date checked in TryGetDateOrAlert
                dataloadVerifyModel.Alert = Alert.Failure("The File Date year must be between " + Core.Constants.Years.MinDateYear + " and " + currentDate.Year + ".");
                return dataloadVerifyModel;
            }

            var dateReceived = request.DateReceived.GetDate(); // checked

            if (dateReceived.Year > currentDate.Year)
            {
                // min date checked in TryGetDateOrAlert
                dataloadVerifyModel.Alert = Alert.Failure("The Received Date year must be between " + Core.Constants.Years.MinDateYear + " and " + currentDate.Year + ".");
                return dataloadVerifyModel;
            }

            if (!request.DataloadFileName.StartsWith(jurisdiction.Key))
            {
                dataloadVerifyModel.Alert = Alert.Failure("The File Name does not match the Jurisdiction.");
                return dataloadVerifyModel;
            }

            var eventItem = new DataloadLogEntry
            {
                Name = "Dataload Event Created.",
                StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                Status = ProcessRunStatus.Running.Description,
                Source = "iMPACT"
            };
            request.Log.Add(eventItem);

            try
            {
                var result = CreateDataload(request, jurisdiction);
                if (!result.Item2.IsSuccess())
                {
                    dataloadVerifyModel.Alert = result.Item2;
                    eventItem.Status = ProcessRunStatus.Error.Description;
                    return dataloadVerifyModel;
                }

                var dataload = result.Item1;
                dataloadVerifyModel.DataloadEventKey = dataload.Key;
                eventItem.Status = ProcessRunStatus.Completed.Description;
                eventItem.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                dataload.Status = request.Status = ProcessRunStatus.QueuedForLoad.Key;
                if (dataload.VerifyLog is null)
                {
                    dataload.VerifyLog = new List<DataloadLogEntry>();
                }

                dataload.VerifyLog.Add(eventItem);
                dataload.VerifyLog.Add(new DataloadLogEntry
                {
                    Name = "Preparing mapout data for load.",
                    Source = "iMPACT",
                    Status = "Waiting...",
                    StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss")
                });
                _mediator.SaveToRavenDb(dataload);

                var destinationDir = PathUtility.SuitMessages;
                var mapoutFileNameWithDataloadKey = "mapout_" + dataload.Key + "_" + OrderType.GetFor(request.PrimaryOrSecondary?.SelectedValue?.Key).OrDefault().Description + ".txt";
                var destinationFilePath = Path.Combine(destinationDir, mapoutFileNameWithDataloadKey);
                try
                {
                    _mediator.DeleteFile(destinationFilePath);
                    _mediator.CopyFile(mapoutFilePath, destinationFilePath);
                }
                catch (Exception e)
                {
                    aeridyAndDevLogger.Error("Error copying mapout file to message directory - " + request.FileName + " -- ", e);
                    dataloadVerifyModel.Alert = Alert.Failure(" failed to copy mapout file to message directory - " + e.Message, 500);
                    return dataloadVerifyModel;
                }

                var userLoginName = _mediator.CurrentUser().LoginName;
                var isPrimaryDataload = OrderType.GetFor(request.PrimaryOrSecondary?.SelectedValue?.Key) == OrderType.Primary;
                _ravenDbMessageRepository.Save(new StartDataloadLoadAsync.Request(mapoutFileNameWithDataloadKey, request.FileName, dataloadVerifyModel.DataloadEventKey, isPrimaryDataload, userLoginName), userLoginName, optionalFileName:"Dataload_" + GetValidFileName.CleanFileName(request.FileName));
            }
            catch (Exception exception)
            {
                dataloadVerifyModel.Alert = Alert.Failure("Error creating dataload event " + exception.Message, 500);
                aeridyAndDevLogger.Error("Unable to create dataload event for " + request.FileName, exception);
                eventItem.Status = ProcessRunStatus.Error.Description;
                return dataloadVerifyModel;
            }
            finally
            {
                eventItem.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
            }

            dataloadVerifyModel.Alert = Alert.Success("");
            return dataloadVerifyModel;
        }

        // ReSharper disable once SuggestBaseTypeForParameter

        private Tuple<Core.Service.EnterpriseData.Dataload, Alert> CreateDataload(Request request, Jurisdiction jurisdiction)
        {
            var dateReceived = request.DateReceived.GetDate();
            var fileDate = request.DataloadFileDate.GetDate();
            var dataloadEvent = new Core.Service.EnterpriseData.Dataload
            {
                Key = _mediator.GetDataloadKey(jurisdiction.Key),
                JurisdictionKey = jurisdiction.Key,
                FileDate = fileDate,
                FileName = request.DataloadFileName,
                IsOneOff = request.PrimaryOrSecondary?.SelectedValue?.Key == OrderType.Secondary.Key,
                DateReceived = dateReceived,
                LoadComments = request.LoadComments,
                YearsInFile = request.YearsInFile,
                Source = request.Source,
                Status = request.Status,
                TypeOfFile = request.TypeOfFile,
                PurposeOfFile = request.PurposeOfFile,
                IsManualEntry = request.IsManualEntry
            };
            var result = _mediator.SaveToRavenDb(dataloadEvent);
            if (!result.IsSuccess())
            {
                return new Tuple<Core.Service.EnterpriseData.Dataload, Alert>(null, result);
            }

            return new Tuple<Core.Service.EnterpriseData.Dataload, Alert>(dataloadEvent, Alert.Empty());
        }

        protected override DataloadVerifyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DataloadVerifyModel
                {
                    Alert = alert
                };
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.JurisdictionId); // checked
            return Create(jurisdiction, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyModel>
        {
            public string DataloadEventKey { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DataloadFileDate { get; set; } = "";
            public string DataloadFileName { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Date)]
            public string DateReceived { get; set; } = "";
            public string FileName { get; set; }
            public bool IsManualEntry { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
            public string JurisdictionId { get; set; } = "";
            public string LoadComments { get; set; }

            public IList<DataloadLogEntry> Log { get; set; } = new List<DataloadLogEntry>();
            public string Source { get; set; }
            public string Status { get; set; }
            public string TypeOfFile { get; set; }
            public string PurposeOfFile { get; set; }
            public string YearsInFile { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(OrderType))]
            public DropDownListRequestModelHavingSelectedValueWithKey PrimaryOrSecondary { get; set; }
        }
    }
}