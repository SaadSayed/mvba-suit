using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadAngular : RequestHandler<GetDataloadAngular.Request, DataloadVerifyModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadVerifyModel GetStatus(Core.Service.EnterpriseData.Dataload dataload, DataloadVerifyModel model, bool filterLogEntries)
        {
            try
            {
                if (dataload.VerifyLog?.Any() == true)
                {
                    FilterLog(dataload.VerifyLog, model, filterLogEntries);
                }

                if (!model.DataloadFileDate.HasValue)
                {
                    model.DataloadFileDate = dataload.FileDate;
                }

                if (model.DataloadFileName is null)
                {
                    model.DataloadFileName = dataload.FileName;
                }

                model.Status = dataload.Status;
                if (model.Jurisdiction is null && !(dataload.JurisdictionKey is null))
                {
                    var jurisdiction = _mediator.GetJurisdiction(dataload.JurisdictionKey);

                    model.Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(jurisdiction)).Result;
                    model.Notification = new DataloadNotification
                    {
                        Users = _mediator.Send(new GetUsersMultiSelect.Request(jurisdiction.DataloadNotificationRecipients, true)).Result,
                        Subject = "New dataload for " + jurisdiction.ContractSortName,
                        Message = "A new file has been loaded for " + jurisdiction.ContractSortName + ", file date " + model.DataloadFileDate.DisplayAs_September_23_1976() + "."
                    };

                    var dataloadModel = dataload.MapTo<DataloadListItemModel>();
                    model.Status = ListDataloadsAngular.GetStatusDescription(dataloadModel, jurisdiction);
                }

                if (!(dataload.TotalBaseTax is null))
                {
                    model.TotalBaseTax = dataload.TotalBaseTax.FormatAsDollarValue();
                }

                model.DateReceived = dataload.DateReceived == default(DateTime) ? null : dataload.DateReceived;
                model.HaveDateLoaded = !(dataload.DateLoaded is null);
                if (!(dataload.DateLoaded is null))
                {
                    model.DateLoaded = dataload.DateLoaded.Value.ConvertUTCToLocalDateTime();
                }

                model.Source = dataload.Source;
                model.PurposeOfFile = dataload.PurposeOfFile;
                model.YearsInFile = dataload.YearsInFile;
                model.TypeOfFile = dataload.TypeOfFile;
                model.LoadComments = dataload.LoadComments;
                model.PrimaryOrSecondary = _mediator.Send(new GetOrderTypesDropDownList.Request(dataload.IsOneOff ? OrderType.Secondary : OrderType.Primary)).Result;
                model.IsManualEntry = dataload.IsManualEntry;

                model.ErrorMessages = dataload.ErrorMessages ?? new List<DataloadErrorMessage>();
            }
            catch (Exception exception)
            {
                model.Alert = Alert.Failure("Error Getting dataload verify status for dataload event " + model.DataloadEventKey + ": " + exception.Message, 500);
                aeridyAndDevLogger.Error("Error Getting dataload verify status for dataload event " + model.DataloadEventKey, exception);
                throw;
            }

            model.Alert = Alert.Success("");
            return model;
        }

        private static void FilterLog(IEnumerable<DataloadLogEntry> entries, DataloadVerifyModel model, bool filterLogEntries)
        {
            var nonEmpty = entries.Where(x => !string.IsNullOrEmpty(x.Status)).ToList();
            var filtered = nonEmpty.TakeWhile(x => x.Name != "Take dataload offline.").ToList();
            var loadStart = nonEmpty.LastOrDefault(x => x.Name == "Take dataload offline.");
            if (!(loadStart is null))
            {
                var filteredEnd = nonEmpty.SkipWhile(x => !ReferenceEquals(x, loadStart)).ToList();
                filtered.AddRange(filteredEnd);
            }

            model.CanFilterLogEntries = filtered.Count != nonEmpty.Count;
            model.Log = filterLogEntries ? filtered : nonEmpty;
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
            var model = new DataloadVerifyModel { DataloadEventKey = request.DataloadEventKey };
            model.Log = model.Log.Where(x => x.Status != ProcessRunStatus.Running.Description).ToList();

            var dataload = _mediator.TryGetDataload(request.DataloadEventKey);
            if (dataload is null)
            {
                model.Alert = Alert.Failure("Dataload '" + request.DataloadEventKey + "' not found.");
                return model;
            }
            return GetStatus(dataload, model, request.FilterLogEntries);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadVerifyModel>
        {
            public Request(string dataloadEventKey, bool filterLogEntries = true)
            {
                DataloadEventKey = dataloadEventKey;
                FilterLogEntries = filterLogEntries;
            }

            [TsNotNull, NotNull]
            public string DataloadEventKey { get; }
            public bool FilterLogEntries { get; }
        }
    }
}