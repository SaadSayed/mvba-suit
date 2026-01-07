using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SearchWorkOrders : RequestHandler<SearchWorkOrders.Request, ReactPageableResponseListModel<WorkOrderListItemModel>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchWorkOrders(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactPageableResponseListModel<WorkOrderListItemModel> Get(Request request)
        {
            var pageSize = request.ItemsPerPage == 0 ? GetMenuModel.PageSize : request.ItemsPerPage;

            if (request.PageNumber <= 0)
            {
                request.PageNumber = 1; // 1 based in React but 0 based in Angular
                // return new ReactPageableResponseListModel<WorkOrderListItemModel>(null, null, Alert.Failure(nameof(request.PageNumber)+" must be greater than zero."));
            }

            if (request.Filter is null)
            {
                request.Filter = new WorkOrderFilterRequestModel();
            }

            List<WorkOrderRow> allMatchingWorkOrderEvents;
            var terms = request.SearchTerm is null || request.SearchTerm.IsNullOrEmpty(true) ? new string[] { } : request.SearchTerm.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<WorkOrderRow, WorkOrderSearchIndex>()
                    .ProjectInto<WorkOrderRow>();

                if (terms.Any())
                {
                    var termLookup = terms.Select(x=>x.ToLower()).ToHashSet();
                    var statuses = WorkOrderStatus.GetAll()
                        .Where(x => x.Description.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).All(y => termLookup.Contains(y.ToLower())) || x.ShortDescription.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).All(y => termLookup.Contains(y.ToLower())))
                        .ToList();
                    if (statuses.Any())
                    {
                        var workOrderStatus = statuses.First();
                        request.Filter.StatusId = workOrderStatus.Key;
                        var statusTerms = (workOrderStatus.Description+" "+workOrderStatus.ShortDescription).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.ToLower()).ToHashSet();
                        statusTerms.Add(workOrderStatus.Key.ToLower());
                        terms = terms.Where(x => !statusTerms.Contains(x.ToLower())).ToArray(); // remove the words that are in the status description from the search terms
                    }
                }

                query = Filter(query, request.Filter);
                allMatchingWorkOrderEvents = session.GetAllFrom(query).ToList();
            }

            var letterTemplates = _mediator.GetAllLetterTemplates().ToDictionary(x => x.ControlNumber);

            var filteredWorkOrderEvents = allMatchingWorkOrderEvents
                .Where(x=> PostFilter(x, terms, letterTemplates))
                .ToList();
            var items = filteredWorkOrderEvents
                    .Select(x => ConvertWorkOrderListItemModel(x, letterTemplates))
                    .ToList();
            var sorted = SortBy(items, request).ToList();
            var paged = sorted.Skip((request.PageNumber-1) * pageSize) // page number is 1-based
                .Take(pageSize)
                .ToList();
            var pagination = new Pagination
            {
                CurrentPage = request.PageNumber, // 1-based
                ItemsPerPage = pageSize,
                TotalItems = items.Count
            };
            var workOrderSearchModel = new ReactPageableResponseListModel<WorkOrderListItemModel>(paged, pagination, Alert.Empty());

            return workOrderSearchModel;
        }

        private bool PostFilter(WorkOrderRow workOrderRow, string[] searchTerms, IReadOnlyDictionary<string, RavenLetterTemplate> letterTemplates)
        {
            if (!searchTerms.Any())
            {
                return true;
            }

            // all the terms have to appear in one of the fields, but no one field has to have all terms
            foreach (var searchTerm in searchTerms)
            {
                var numberMatches = workOrderRow.Number.Equals(searchTerm, StringComparison.CurrentCultureIgnoreCase);
                var jurisdictionNameMatches = !string.IsNullOrEmpty(workOrderRow.JurisdictionName) && workOrderRow.JurisdictionName.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1;
                var jurisdictionCodeMatches = !string.IsNullOrEmpty(workOrderRow.JurisdictionCode) && workOrderRow.JurisdictionCode.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1;
                var letterTemplateNameMatches = false;
                if (!(workOrderRow.LetterTemplate is null))
                {
                    if (letterTemplates.TryGetValue(workOrderRow.LetterTemplate, out var letterTemplate))
                    {
                        letterTemplateNameMatches = letterTemplate.Name.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1;
                    }
                }

                var letterDate = workOrderRow.LetterDate.HasValue ? workOrderRow.LetterDate.DisplayAs_Monday_September_23_1976() + " " + workOrderRow.LetterDate.DisplayAs_09_1976() : "";
                var letterDateMatches = letterDate.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) != -1;

                if (!numberMatches && !jurisdictionNameMatches && !jurisdictionCodeMatches && !letterTemplateNameMatches && !letterDateMatches)
                {
                    return false;
                }
            }

            return true;
        }

        private static IRavenQueryable<WorkOrderRow> Filter(IRavenQueryable<WorkOrderRow> query, WorkOrderFilterRequestModel filter)
        {
            if (!(filter.JurisdictionKeys is null) && filter.JurisdictionKeys.Any())
            {
                query = query.Where(x => x.JurisdictionCode.In(filter.JurisdictionKeys));
            }

            if (!(filter.LetterTemplateIds is null) && filter.LetterTemplateIds.Any())
            {
                query = query.Where(x => x.LetterTemplate.In(filter.LetterTemplateIds));
            }

            if (!filter.StatusId.IsNullOrEmpty(true))
            {
                var failedKeys = new[] { WorkOrderStatus.Failed.Key, WorkOrderStatus.Failed.Description };
                var processedKeys = new[] { WorkOrderStatus.Processed.Key, WorkOrderStatus.Processed.Description };
                var failedOrProcessedKeys = failedKeys.Concat(processedKeys).Distinct().ToList();
                var status = filter.StatusId;
                if (WorkOrderStatus.GetFor(status) == WorkOrderStatus.Processed)
                {
                    query = query.Where(x => x.LastEventStatus.In(processedKeys));
                }               
                else if (WorkOrderStatus.GetFor(status) == WorkOrderStatus.Failed)
                {
                    query = query.Where(x => x.LastEventStatus.In(failedKeys));
                }
                else //if (WorkOrderStatus.GetFor(status) == WorkOrderStatus.ReadyForProcessing)
                {
                    query = query.Where(x => !x.LastEventStatus.In(failedOrProcessedKeys));
                }
            }

            if (!(filter.Years is null) && filter.Years.Any())
            {
                var years = filter.Years.Select(x => x.TryGetYear()).Where(x=>x > 0).ToList();
                query = query.Where(x => x.SortDateYear.In(years));
            }

            if (!(filter.Months is null) && filter.Months.Any())
            {
                var months = filter.Months.Select(x => x.TryGetMonth()).Where(x => x > 0).ToList();
                query = query.Where(x => x.SortDateMonth.In(months));
            }

            return query;
        }

        private static WorkOrderListItemModel ConvertWorkOrderListItemModel(WorkOrderRow workOrderRow, IReadOnlyDictionary<string, RavenLetterTemplate> letterTemplates)
        {
            RavenLetterTemplate lt = null;
            var haveLetterTemplate = !(workOrderRow.LetterTemplate is null) && letterTemplates.TryGetValue(workOrderRow.LetterTemplate, out lt);
            var model = new WorkOrderListItemModel
            {
                Id = workOrderRow.Number,
                EventId = WorkOrderEvent.CreateId(workOrderRow),
                JurisdictionName = GetWorkOrderJurisdictionDisplayName(workOrderRow.JurisdictionName, workOrderRow.JurisdictionCode),
                JurisdictionCode = workOrderRow.JurisdictionCode,
                LetterTemplate = haveLetterTemplate ? lt.Id.Split('/').Last() : workOrderRow.LetterTemplate,
                LetterTemplateName = haveLetterTemplate ? lt.Name : workOrderRow.LetterTemplate,
                Status = GetStatusDescription(),
                LetterDate = workOrderRow.LetterDate?.ToIso8601String(),
                LetterCount = workOrderRow.LetterCount,
                PropertyCount = workOrderRow.PropertyCount,
                RequestDate = workOrderRow.RequestDate.ToIso8601String()
            };
            return model;

            string GetStatusDescription()
            {

                if (string.IsNullOrEmpty(workOrderRow.LastEventStatus))
                {
                    return WorkOrderStatus.ReadyForProcessing.Description;
                }
                // if (workOrderRow.EventCount == 0)
                // {
                //     return WorkOrderStatus.ReadyForProcessing.Description;
                // }

                return WorkOrderStatus.GetFor(workOrderRow.LastEventStatus).Description;
            }
        }

        private static string GetWorkOrderJurisdictionDisplayName(string jurisdictionName, string jurisdictionCode)
        {
            return jurisdictionName + " (" + jurisdictionCode + ")";
        }

        private IEnumerable<WorkOrderListItemModel> SortBy(List<WorkOrderListItemModel> items, Request request)
        {
            var sortBy = WorkOrderSearchSortByOptions.GetFor(request.SortBy).OrDefault();
            if (sortBy == WorkOrderSearchSortByOptions.Id)
            {
                return request.OrderByDescending ? items.OrderByDescending(x => x.Id) : items.OrderBy(x => x.Id);
            }

            if (sortBy == WorkOrderSearchSortByOptions.JurisdictionCode)
            {
                return request.OrderByDescending ? items.OrderByDescending(x => x.JurisdictionCode) : items.OrderBy(x => x.JurisdictionCode);
            }

            if (sortBy == WorkOrderSearchSortByOptions.JurisdictionName)
            {
                var jurisdictionCache = _mediator.GetJurisdictionCache();
                return request.OrderByDescending ? items.OrderByDescending(x => jurisdictionCache.Get(x.JurisdictionCode).ContractSortName) : items.OrderBy(x => jurisdictionCache.Get(x.JurisdictionCode).ContractSortName);
            }

            if (sortBy == WorkOrderSearchSortByOptions.LetterTemplate)
            {
                return request.OrderByDescending ? items.OrderByDescending(x => x.LetterTemplateName) : items.OrderBy(x => x.LetterTemplateName);
            }

            if (sortBy == WorkOrderSearchSortByOptions.Status)
            {
                return request.OrderByDescending ? items.OrderByDescending(x => x.Status) : items.OrderBy(x => x.Status);
            }

            if (sortBy == WorkOrderSearchSortByOptions.Requester)
            {
                return request.OrderByDescending ? items.OrderByDescending(x => x.Requester) : items.OrderBy(x => x.Requester);
            }

            if (sortBy == WorkOrderSearchSortByOptions.LetterDate)
            {
                return request.OrderByDescending || request.SortBy is null 
                    ? items.OrderByDescending(x => x.LetterDate.TryGetDate()).ThenBy(x=>x.JurisdictionName).ThenByDescending(x=>x.RequestDate) 
                    : items.OrderBy(x => x.LetterDate.TryGetDate()).ThenBy(x => x.JurisdictionName).ThenByDescending(x => x.RequestDate);
            }

            return items;
        }

        protected override ReactPageableResponseListModel<WorkOrderListItemModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactPageableResponseListModel<WorkOrderListItemModel>(null, null, alert);
            }
            if (!(request.Filter is null) &&
                (request.Filter.JurisdictionKeys is null || request.Filter.JurisdictionKeys.Count == 0) &&
                (request.Filter.LetterTemplateIds is null || request.Filter.LetterTemplateIds.Count == 0) &&
                string.IsNullOrEmpty(request.Filter.StatusId) &&
                (request.Filter.Years is null || request.Filter.Years.Count == 0) &&
                (request.Filter.Months is null || request.Filter.Months.Count == 0))
            {
                request.Filter = null;
            }

            if (!(request.Filter is null))
            {
                if (!request.Filter.IsValidRequestComponent(out var componentAlert))
                {
                    return new ReactPageableResponseListModel<WorkOrderListItemModel>(null, null, componentAlert);
                }

                if (!(request.Filter.JurisdictionKeys is null) && request.Filter.JurisdictionKeys.Any())
                {
                    request.Filter.JurisdictionKeys = request.Filter.JurisdictionKeys; // checked
                }
                if (!(request.Filter.LetterTemplateIds is null) && request.Filter.LetterTemplateIds.Any())
                {
                    foreach (var letterTemplateId in request.Filter.LetterTemplateIds)
                    {
                        var letterTemplate = _mediator.TryGetLetterTemplate(letterTemplateId);
                        if (letterTemplate is null)
                        {
                            return new ReactPageableResponseListModel<WorkOrderListItemModel>(null, null, Alert.GetIdInvalidForTypeAlert<RavenLetterTemplate>(letterTemplateId));
                        }
                    }
                }
            }

            return Get(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactPageableResponseListModel<WorkOrderListItemModel>>
        {
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int ItemsPerPage { get; set; }
            [TsNull, CanBeNull]
            public string SearchTerm { get; set; }
            /// <summary>
            /// 1-based in React but 0-based in Angular
            /// </summary>
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(WorkOrderSearchSortByOptions))]
            public string SortBy { get; set; } = nameof(WorkOrderListItemModel.LetterDate);
            public bool OrderByDescending { get; set; } = true;
            [TsNull, CanBeNull]
            // ReSharper disable once MemberHidesStaticFromOuterClass
            public WorkOrderFilterRequestModel Filter { get; set; }
        }
    }
}