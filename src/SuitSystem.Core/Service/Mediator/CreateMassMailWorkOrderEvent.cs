using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class CreateMassMailWorkOrderEvent : RequestHandler<CreateMassMailWorkOrderEvent.Request, Tuple<WorkOrderEvent, Alert>>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateMassMailWorkOrderEvent(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private static MassMailReportOptions GetMassMailReportOptions(MassMailReportOptions options, DateTime currentDateTime, [CanBeNull] string batchKey, IEnumerable<EnterprisePropertyAccount> propertyAccounts)
        {
            var forStorage = options.MapTo<MassMailReportOptions>();
            forStorage.CurrentDateTime = currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            forStorage.BatchKey = batchKey;
            if (!string.IsNullOrEmpty(batchKey))
            {
                forStorage.PropertyAccounts = propertyAccounts
                    .Select(GetMassMailPropertyAccount)
                    .ToList();
            }

            return forStorage;
        }

        private static MassMailPropertyAccount GetMassMailPropertyAccount(EnterprisePropertyAccount x)
        {
            return new MassMailPropertyAccount
            {
                AccountNumber = x.AccountNumber,
                GeoNumber = x.GeoNumber,
                AssessedName = x.OwnerName
            };
        }

        protected override Tuple<WorkOrderEvent, Alert> Handle(Request request)
        {
            var workOrderEvent = new WorkOrderEvent
            {
                TransactionDate = request.FileNameDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                RunType = request.Options.RunType,
                ReportType = WorkOrderReportType.MassMail.Key,
                AlteringUserLoginName = request.Options.AlteringUserLoginName,
                Comments = request.Options.ReportComments,
                Status = WorkOrderStatus.ReadyForProcessing.Key,
                MassMailReportOptions = GetMassMailReportOptions(request.Options, request.CurrentDateTime, request.Batch?.BatchId, request.PropertyAccounts)
            };
            if (request.WorkOrder.Events is null)
            {
                request.WorkOrder.Events = new List<WorkOrderEvent>();
            }

            request.WorkOrder.Events.Add(workOrderEvent);
            _ravenDbSaveService.Save(request.WorkOrder);
            return new Tuple<WorkOrderEvent, Alert>(workOrderEvent, Alert.Empty());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<WorkOrderEvent, Alert>>
        {
            public Request(DateTime fileNameDateTime, DateTime currentDateTime, MassMailReportOptions options, RavenWorkOrder workOrder, RavenBatch batch, List<EnterprisePropertyAccount> propertyAccounts)
            {
                FileNameDateTime = fileNameDateTime;
                Options = options;
                WorkOrder = workOrder;
                Batch = batch;
                PropertyAccounts = propertyAccounts;
                CurrentDateTime = currentDateTime;
            }

            public DateTime FileNameDateTime { get; }
            public MassMailReportOptions Options { get; }
            public RavenWorkOrder WorkOrder { get; }
            public RavenBatch Batch { get; }
            public List<EnterprisePropertyAccount> PropertyAccounts { get; }
            public DateTime CurrentDateTime { get; }
        }
    }
}