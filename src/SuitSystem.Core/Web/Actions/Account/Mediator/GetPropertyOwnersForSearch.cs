using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.SubstantialAccountService.Models;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyOwnersForSearch : RequestHandler<GetPropertyOwnersForSearch.Request, PropertyOwnerSearchResponseModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyOwnersForSearch(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public PropertyOwnerSearchResponseModel Get(SubstantialListQueryModel queryModel, OwnerPagingData pagingData, IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            HashSet<string> subjurisdictionKeys = null;
            if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
            {
                subjurisdictionKeys = queryModel.SubjurisdictionKeys.ToHashSet();
            }

            var pageSize = queryModel.PageSize == 0 ? GetMenuModel.PageSize : queryModel.PageSize;
            var userModels = _mediator.CreateUserCache();

            if (pagingData?.List.Any() != true)
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var rows = GetPropertyOwners(session, queryModel, subjurisdictionKeys, PropertyOwnersUsage.SubstantialList, selectedEnterprisePropertyAccountIds);
                    pagingData = new OwnerPagingData
                    {
                        List = rows.Select(GetPropertyOwnerPagingData)
                            .ToList()
                    };
                    pagingData.TotalCount = pagingData.List.Count;
                }
            }

            var propertyOwners = pagingData.List.Skip(queryModel.PageNumber * pageSize).Take(pageSize).ToList();
            var enterprisePropertyAccountIds = new List<string>();
            var responseModel = new PropertyOwnerSearchResponseModel
            {
                PageSize = pageSize,
                List = propertyOwners.Select(x =>
                    {
                        var result = new PropertyOwnerSearchModel
                        {
                            OwnerKey = x.OwnerKey,
                            OwnerName = x.OwnerName,
                            OwnerAddress = _mediator.Send(new ConvertAddressToString.Request(x.Address)).Result,
                            BaseTax = x.BaseTax,
                            TotalDue = x.TotalDue,
                            FilteredPropertyAccountCount = x.FilteredPropertyAccountCount,
                            UnmatchedPropertyAccountCountForCriteria = x.UnmatchedPropertyAccountCountForCriteria,
                            IsMoreThanInlineCountLimit = x.FilteredPropertyAccountCount > Core.Constants.RavenDB.Paging.PropertyAccountLimitForOwner,
                            EnterprisePropertyAccountIds = x.FilteredPropertyAccountCount > Core.Constants.RavenDB.Paging.PropertyAccountLimitForOwner ? new List<string>() : x.EnterprisePropertyAccountIds.Take(Core.Constants.RavenDB.Paging.PropertyAccountLimitForOwner).ToList()
                        };
                        enterprisePropertyAccountIds.AddRange(result.EnterprisePropertyAccountIds);
                        return result;
                    })
                    .ToList(),
                TotalCount = pagingData.TotalCount
            };
            var enterprisePropertyAccounts = new List<EnterprisePropertyAccount>();

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                for (var i = 0; i < Core.Constants.RavenDB.Paging.RavenQueryLimitPerSession && i * Core.Constants.RavenDB.Paging.RavenClientPageSize < enterprisePropertyAccountIds.Count; i++)
                {
                    var pagedPropertyAccountIds = enterprisePropertyAccountIds.Skip(i * Core.Constants.RavenDB.Paging.RavenClientPageSize).Take(Core.Constants.RavenDB.Paging.RavenClientPageSize);
                    enterprisePropertyAccounts.AddRange(session.Query<PropertyAccountRow, PropertyAccountIndex>()
                        .Where(y => y.EnterprisePropertyAccountId.In(pagedPropertyAccountIds))
                        .OfType<EnterprisePropertyAccount>()
                        .ToList());
                }
            }

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            responseModel.List.ForEach(x =>
            {
                x.PropertyAccounts = enterprisePropertyAccounts
                    .Where(y => y.EnterprisePropertyAccountId.In(x.EnterprisePropertyAccountIds))
                    .OrderBy(y => x.EnterprisePropertyAccountIds.IndexOf(y.EnterprisePropertyAccountId))
                    .Select(y => _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(y, queryModel.Jurisdiction, subjurisdictionKeys, queryModel, userModels, subjurisdictionCache)).Result)
                    .ToList();
            });
            if (queryModel.PageNumber == 0)
            {
                responseModel.PagingData = pagingData;
            }

            return responseModel;
        }

        private static PropertyOwnerPagingData GetPropertyOwnerPagingData(PropertyOwnerSearchModel y)
        {
            return new PropertyOwnerPagingData
            {
                OwnerKey = y.OwnerKey,
                OwnerName = y.OwnerName,
                Address = y.Address,
                BaseTax = y.BaseTax,
                TotalDue = y.TotalDue,
                FilteredPropertyAccountCount = y.FilteredPropertyAccountCount,
                UnmatchedPropertyAccountCountForCriteria = y.TotalPropertyAccountCount - y.FilteredPropertyAccountCount,
                EnterprisePropertyAccountIds = y.PropertyAccounts.Select(x => x.EnterprisePropertyAccountId).ToList()
            };
        }

        private IEnumerable<PropertyOwnerSearchModel> GetPropertyOwners(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, PropertyOwnersUsage usage, [CanBeNull] IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            var rows = _mediator.Send(new QueryPropertyOwnerData.Request(querySession, queryModel, subjurisdictionKeys, usage, selectedEnterprisePropertyAccountIds)).Result.Select(x => x.Item1);
            return queryModel.SortBy == Option_SortBy.Name
                ? rows.OrderBy(x => x.OwnerName)
                : rows.OrderByDescending(x => x.TotalDue).ThenBy(x => x.OwnerName);
        }

        protected override PropertyOwnerSearchResponseModel Handle(Request request)
        {
            return Get(request.QueryModel, request.PagingData, request.SelectedEnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyOwnerSearchResponseModel>
        {
            public Request(SubstantialListQueryModel queryModel, OwnerPagingData pagingData, IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
            {
                QueryModel = queryModel;
                PagingData = pagingData;
                SelectedEnterprisePropertyAccountIds = selectedEnterprisePropertyAccountIds;
            }

            public SubstantialListQueryModel QueryModel { get; }
            public OwnerPagingData PagingData { get; }
            public IReadOnlyCollection<string> SelectedEnterprisePropertyAccountIds { get; }
        }
    }
}