using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListWorkOrderStatus : RequestHandler<ListWorkOrderStatus.Request, WorkOrderStatusModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ListWorkOrderStatus(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private WorkOrderStatusModel List(Request request)
        {
            var pageSize = request.PageSize == 0 ? GetMenuModel.PageSize : request.PageSize;
            var jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .ToDictionary(x => x.JurisdictionCode, x => x.GetContractSortNameWithOfflineStatus());

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenWorkOrder, WorkOrderStatusIndex>(session).Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(1)))
                    .ProjectInto<WorkOrderStatusRow>()
                    .Statistics(out var stats);

                query = query.SearchTextUsingOr(x => x.WorkOrderStatusInfo, request.SearchTerm);

                query = query.OrderByDescending(x => x.RequestDate);

                var page = query
                    .Skip(request.PageNumber * pageSize)
                    .Take(pageSize).ToList()
                    .Select(x => ConvertWorkOrderStatusListItemModel(jurisdictions, x))
                    .ToList();

                return new WorkOrderStatusModel
                {
                    PageSize = pageSize,
                    List = page,
                    TotalCount = stats.TotalResults
                };
            }
        }

        private WorkOrderStatusListItemModel ConvertWorkOrderStatusListItemModel(IReadOnlyDictionary<string, string> jurisdictions, WorkOrderStatusRow workOrderStatusRow)
        {
            jurisdictions.TryGetValue(workOrderStatusRow.JurisdictionCode, out var jurisdictionName);
            var outputFile = workOrderStatusRow.OutputFile is null
                ? new KeyValue("", "")
                : new KeyValue($"{Path.GetFileName(workOrderStatusRow.OutputFile)}{(_mediator.FileExists(workOrderStatusRow.OutputFile) ? "" : " (Deleted)")}", workOrderStatusRow.OutputFile);
            return new WorkOrderStatusListItemModel
            {
                WorkOrderId = workOrderStatusRow.WorkOrderId,
                Jurisdiction = jurisdictionName,
                Status = WorkOrderStatus.GetFor(workOrderStatusRow.Status ?? WorkOrderStatus.ReadyForProcessing.Key).Description,
                ReportType = WorkOrderReportType.GetFor(workOrderStatusRow.ReportType).Description,
                RequestDate = workOrderStatusRow.RequestDate,
                OutputFile = outputFile,
                ErrorMessage = workOrderStatusRow.ErrorMessage,
                HasError = !string.IsNullOrEmpty(workOrderStatusRow.ErrorMessage),
                OutputFileExists = !string.IsNullOrEmpty(outputFile.Value)
            };
        }

        protected override WorkOrderStatusModel Handle(Request request)
        {
            return List(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<WorkOrderStatusModel>
        {
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            public string SearchTerm { get; set; }
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
        }
    }
}