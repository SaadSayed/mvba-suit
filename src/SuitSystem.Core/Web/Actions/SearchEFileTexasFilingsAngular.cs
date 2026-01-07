using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SearchEFileTexasFilingsAngular : RequestHandler<SearchEFileTexasFilingsAngular.Request, EFileTexasDocumentFilingPage>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public SearchEFileTexasFilingsAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private EFileTexasDocumentFilingPage GetPage(Request requestModel)
        {
            var user = _mediator.CurrentUser();
            var pageSize = requestModel.PageSize == 0 ? GetMenuModel.PageSize : requestModel.PageSize;

            var eFileTexasDocumentFilingPage = new EFileTexasDocumentFilingPage
            {
                PageSize = pageSize
            };

            List<SuitCaseEFileFilingDetail> items;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.QueryMapReduce<SuitCaseEFileFilingDetail, SuitCaseEFileFilingDetailsMapReduceIndex>()
                    .Statistics(out var stats);

                if (!_mediator.CurrentUserPermissions().ToSeeOthersEFilingsInTheMasterList)
                {
                    query = query.Where(x => x.CreatedById == user.Id);
                }

                query = query.SearchTextUsingAnd(x => x.KeywordSearchText, requestModel.SearchTerm);

                if (!(requestModel.Filter is null))
                {
                    query = AddFilter(query, requestModel.Filter);

                    if (!(requestModel.SelectedFilings is null) && requestModel.SelectedFilings.Count > 0)
                    {
                        query = query.Where(x => x.FilingId.In(requestModel.SelectedFilings));
                    }
                }

                query = AddSortBy(query, requestModel.SortBy, requestModel.OrderByDescending);
                items = query
                    .Skip(requestModel.PageNumber * pageSize)
                    .Take(pageSize)
                    .ToList();
                eFileTexasDocumentFilingPage.TotalCount = stats.TotalResults;
            }

            var fetchQueued = new HashSet<string>();

            eFileTexasDocumentFilingPage.List = items
                .Select(x=>Convert(x, fetchQueued))
                .ToList();

            return eFileTexasDocumentFilingPage;
        }

        private static IRavenQueryable<SuitCaseEFileFilingDetail> AddFilter(IRavenQueryable<SuitCaseEFileFilingDetail> query, EFileTexasFilterModel filter)
        {
            var filingCounty = GetCountiesDropDownList.TryGetSelectedCounty(filter.FilingCounty);
            if (!(filingCounty is null))
            {
                query = query.Where(x => x.FilingCountyId == filingCounty.Id);
            }

            var filingCourt = filter.FilingCourt.SelectedValue?.Id;
            if (filingCourt > 0)
            {
                query = query.Where(x => x.FilingCourtId == filingCourt);
            }

            var user = filter.Submitter.SelectedValue?.Key;
            if (!string.IsNullOrEmpty(user))
            {
                query = query.Where(x => x.SubmitterName == user);
            }

            var statusKey = filter.Status.SelectedValue?.Key;
            if (!string.IsNullOrEmpty(statusKey))
            {
                var status = EFileTexasFilingStatus.GetFor(statusKey);
                query = query.Where(x => x.Status == status);
            }

            if (filter.EndDate.HasValue)
            {
                filter.EndDate = filter.EndDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            if (filter.StartDate.HasValue && filter.EndDate.HasValue)
            {
                return query.Where(x => x.StatusDate >= filter.StartDate && x.StatusDate <= filter.EndDate);
            }

            if (filter.StartDate.HasValue)
            {
                return query.Where(x => x.StatusDate >= filter.StartDate);
            }

            return filter.EndDate.HasValue ? query.Where(x => x.StatusDate <= filter.EndDate) : query;
        }

        private EFileTexasDocumentFilingModel Convert(SuitCaseEFileFilingDetail filingDetail, ISet<string> fetchQueued)
        {
            // if (filingDetail.Status == EFileTexasFilingStatus.Submitting ||
            //     filingDetail.Status == EFileTexasFilingStatus.Submitted ||
            //     filingDetail.Status == EFileTexasFilingStatus.UnderReview)
            // {
            //     if (!fetchQueued.Contains(filingDetail.EnvelopeNumber) && !(filingDetail.EnvelopeNumber is null))
            //     {
            //         var userLoginName = _mediator.CurrentUser().LoginName;
            //         var request = new UsLegalProNfrcRequest { EnvelopeId = filingDetail.EnvelopeNumber };
            //         _ravenDbMessageRepository.Save(request, MessageSource.Suit, MessageTaskType.UpdateData, userLoginName, MessagePriority.EFileTexasHandleCaseFilingResponse);
            //         fetchQueued.Add(filingDetail.EnvelopeNumber);
            //     }
            // }
            var model = new EFileTexasDocumentFilingModel
            {
                Id = filingDetail.CaseId,
                FilingId = filingDetail.FilingId,
                CaseDetails = filingDetail.CaseDetails,
                EnvelopeNumber = filingDetail.EnvelopeNumber ?? "Edit",
                Filing = filingDetail.FilingDetails,
                DocumentId = filingDetail.DocumentId,
                Notes = filingDetail.Notes,
                Status = filingDetail.Status?.Description,
                StatusDate = filingDetail.StatusDate.ConvertToLocalDateTimeIfTimeZoneIsUTC(),
                Submitter = filingDetail.SubmitterName == "Unknown" ? filingDetail.LastUpdatedByName : filingDetail.SubmitterName,
                DateCreated = filingDetail.DateCreated.ConvertToLocalDateTimeIfTimeZoneIsUTC(),
                CauseNumber = filingDetail.CauseNumber,
                ControlNumber = filingDetail.ControlNumber,
                PlaintiffStyling = filingDetail.PlaintiffStyling,
                DefendantStyling = filingDetail.DefendantStyling,
                FilingCountyId = filingDetail.FilingCountyId
            };
            return model;
        }

        private static IRavenQueryable<SuitCaseEFileFilingDetail> AddSortBy(IRavenQueryable<SuitCaseEFileFilingDetail> query, string requestModelSortBy, bool requestModelOrderByDescending)
        {
            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.CaseDetails))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.ControlNumber) : query.OrderBy(x => x.ControlNumber);
            }

            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.EnvelopeNumber))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.EnvelopeNumber) : query.OrderBy(x => x.EnvelopeNumber);
            }

            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.FilingDetails))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.FilingDetails) : query.OrderBy(x => x.FilingDetails);
            }

            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.SubmitterName))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.SubmitterName).ThenByDescending(x => x.CreatedByName) : query.OrderBy(x => x.SubmitterName).ThenBy(x => x.CreatedByName);
            }

            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.Status))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status);
            }

            if (requestModelSortBy == nameof(SuitCaseEFileFilingDetail.Notes))
            {
                return requestModelOrderByDescending ? query.OrderByDescending(x => x.Notes) : query.OrderBy(x => x.Notes);
            }

            return requestModelOrderByDescending ? query.OrderByDescending(x => x.StatusDate) : query.OrderBy(x => x.StatusDate);
        }

        protected override EFileTexasDocumentFilingPage Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFileTexasDocumentFilingPage
                {
                    Alert = alert
                };
            }
            return GetPage(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasDocumentFilingPage>
        {
            public Request()
            {
                // for json
            }

            public Request(EFileTexasFilingRequestModel requestModel)
            {
                Filter = requestModel.Filter;
                OrderByDescending = requestModel.OrderByDescending;
                PageSize = requestModel.PageSize;
                PageNumber = requestModel.PageNumber;
                SearchTerm = requestModel.SearchTerm;
                SelectedFilings = requestModel.SelectedFilings;
                SortBy = requestModel.SortBy;
            }

            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [TsNull, CanBeNull]
            public string SearchTerm { get; set; }
            [TsNull, CanBeNull]
            public string SortBy { get; set; }
            public bool OrderByDescending { get; set; } = true;
            [TsNull, CanBeNull]
            public EFileTexasFilterModel Filter { get; set; }
            [TsNull, CanBeNull]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<int> SelectedFilings { get; set; }
        }
    }
}