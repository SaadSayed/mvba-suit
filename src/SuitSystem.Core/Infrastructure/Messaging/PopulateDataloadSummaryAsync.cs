using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class PopulateDataloadSummaryAsync : RequestHandler<PopulateDataloadSummaryAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public PopulateDataloadSummaryAsync(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        public static string GetDataloadKeyFromFileName(string mapoutFilePath)
        {
            return Path.GetFileNameWithoutExtension(mapoutFilePath)
                .Replace("mapout_", "")
                .Replace("_" + OrderType.Primary.Description, "")
                .Replace("_" + OrderType.Primary.Key, "")
                .Replace(".txt", "");
        }

        private void Load(string mapoutFilePath)
        {
            var summaryRows = new List<DataloadSummaryRow>();
            foreach (var rowData in _mediator.Send(new GetDataloadTaxRecordsFromMapoutFile.Request(_mediator.Send(new ReadFromMapoutFile.Request(mapoutFilePath)).Result, Path.GetFileName(mapoutFilePath))).Result
                         .GroupBy(x => new
                         {
                             x.DataloadPipId,
                             x.AccountNumber,
                             x.JurisdictionCode,
                             x.SubjurisdictionCode,
                             x.TaxYear,
                             x.CancelIndicator,
                             x.PaidIndicator
                         })
                         .Select(StartDataloadLoadAsync.MergeDataloadRows)
                         .GroupBy(x => x.AccountNumber)
                         .SelectMany(x =>
                         {
                             var allPaidOrCanceled = x.All(y => y.CancelIndicator == CancelIndicatorType.Yes.Key || y.PaidIndicator == PaidIndicatorType.Yes.Key);
                             return x.Select(y => new { AllTaxRecordsPaidOrCanceled = allPaidOrCanceled, Row = y });
                         })
                         .GroupBy(x => new
                         {
                             x.Row.SubjurisdictionCode,
                             x.Row.PropertyType,
                             x.Row.TaxYear,
                             x.Row.DelinquencyDate,
                             x.Row.RollbackIndicator,
                             x.Row.CancelIndicator,
                             x.Row.PaidIndicator,
                             x.AllTaxRecordsPaidOrCanceled
                         })
                         .Select(x => x.ToList()))
            {
                var first = rowData.First();
                var row = new DataloadSummaryRow
                {
                    SubjurisdictionKey = Subjurisdiction.CreateKey(first.Row.JurisdictionCode, first.Row.SubjurisdictionCode),
                    PropertyType = PropertyAccountType.GetFor(first.Row.PropertyType),
                    TaxYear = int.Parse(first.Row.TaxYear),
                    CancelIndicator = CancelIndicatorType.GetFor(first.Row.CancelIndicator),
                    PaidIndicator = PaidIndicatorType.GetFor(first.Row.PaidIndicator),
                    DelinquencyDate = first.Row.DelinquencyDate,
                    AccountNumbers = rowData.Select(x => x.Row.AccountNumber).Distinct().ToList(),
                    BaseTax = rowData.Sum(x => x.Row.BaseTax),
                    RollbackIndicator = RollbackIndicatorType.GetFor(first.Row.RollbackIndicator),
                    TaxRecordCount = rowData.Count,
                    AllTaxRecordsPaidOrCanceled = first.AllTaxRecordsPaidOrCanceled
                };
                summaryRows.Add(row);
            }

            var summary = new DataloadSummary
            {
                Data = summaryRows,
                DataloadKey = GetDataloadKeyFromFileName(mapoutFilePath)
            };
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var dataload = session.Load<Dataload>(summary.DataloadKey.ToFullyQualifiedRavenDbId<Dataload>()); 
                summary.JurisdictionKey = dataload.JurisdictionKey; // dataload could be null, let it get an error here
                summary.DataloadFileDate = dataload.FileDate;
            }

            _ravenDbSaveService.Save(summary, false);
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            Load(request.MapoutFilePath);
            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(string mapoutFilePath)
            {
                MapoutFilePath = mapoutFilePath;
            }

            public string MapoutFilePath { get; }
            public MessagePriority Priority => MessagePriority.PopulateDataloadSummaryAsync;
        }
    }
}