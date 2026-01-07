using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ListBatchesForUserAngular : RequestHandler<ListBatchesForUserAngular.Request, BatchListModel>
    {
        private readonly ICachingRepository _cachingRepository;
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBatchesForUserAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator,
            IValidationService validationService,
            ICachingRepository cachingRepository)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
            _validationService = validationService;
            _cachingRepository = cachingRepository;
        }

        private BatchListModel ConvertToList(User user, BatchSortModel batchSortModel)
        {
            var (batchRows, totalResults) = GetBatchRows(user, batchSortModel);
            var usersByLoginName = CreateBatchUserLookup(batchRows);
            var items = GetBatchListItemModels(batchRows, usersByLoginName);

            var addBatchModel = new AddBatchModel();
            var validations = _validationService.For<AddBatchModel>().GetValidations(addBatchModel);
            addBatchModel.Validation = new ValidationModel(validations);

            var defaultBatchId = items.FirstOrDefault(x => x.IsDefault)?.Id;
            return new BatchListModel
            {
                Items = items,
                DefaultBatch = new RadioButtonListModel
                {
                    SelectedKey = defaultBatchId,
                    Values = items.Select(x => new KeyValue(x.Id, x.Name)).ToList()
                },
                Batches = new RadioButtonListModel
                {
                    Values = items
                        .Select(x =>
                        {
                            var value = x.Name;
                            return new KeyValue(x.Id, value, x.IsDefault);
                        })
                        .ToList()
                },
                DefaultBatchId = defaultBatchId,
                AddBatch = addBatchModel,
                TotalCount = totalResults
            };
        }

        private static List<BatchListItemModel> GetBatchListItemModels(IEnumerable<BatchRow> batchRows, IReadOnlyDictionary<string, User> usersByLoginName)
        {
            var page = batchRows
                .Select(x =>
                {
                    User createdBy = null;
                    if (!(x.CreatedByLoginName is null))
                    {
                        usersByLoginName.TryGetValue(x.CreatedByLoginName, out createdBy);
                    }

                    User owner = null;
                    if (!(x.OwnerLoginName is null))
                    {
                        usersByLoginName.TryGetValue(x.OwnerLoginName, out owner);
                    }

                    return new BatchListItemModel(x.Id, x.Name, x.IsDefault)
                    {
                        DateCreated = x.DateCreated,
                        CreatedBy = createdBy is null ? "" : createdBy.DisplayName,
                        CreatedByLoginName = createdBy is null ? "" : createdBy.LoginName,
                        OwnerLoginName = owner is null ? "" : owner.LoginName,
                        Owner = owner is null ? "" : owner.DisplayName
                    };
                })
                .ToList();
            return page;
        }

        private Dictionary<string, User> CreateBatchUserLookup(IReadOnlyCollection<BatchRow> batchRows)
        {
            var usersByLoginName = batchRows
                .Select(x => x.CreatedByLoginName)
                .Concat(batchRows.Select(x => x.OwnerLoginName))
                .Where(x => !(x is null))
                .Distinct()
                .Select(x => _cachingRepository.TryGetByKey<User>(x))
                .Select(x => _mediator.Send(new ResolveUserAlias.Request(x)).Result)
                .Where(x=> null != x)
                .Distinct()
                .ToDictionary(x => x.LoginName, x => x);
            return usersByLoginName;
        }

        private Tuple<List<BatchRow>, int> GetBatchRows(User user, BatchSortModel batchSortModel)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository
                    .Query<BatchRow, BatchSearchIndex>(session)
                    .Where(x => x.OwnerLoginName == user.LoginName)
                    .Statistics(out var stats)
                    .ProjectInto<BatchRow>();

                query = query.SearchTextUsingOr(x => x.SearchTerm, batchSortModel.SearchTerm);

                var batchRows = SortBy(query, batchSortModel).ToList();
                return new Tuple<List<BatchRow>, int>(batchRows, stats.TotalResults);
            }
        }

        private static IEnumerable<BatchRow> SortBy(IRavenQueryable<BatchRow> query, BatchSortModel batchSortModel)
        {
            switch (batchSortModel.SortBy)
            {
                case nameof(BatchListItemModel.Name):
                    return batchSortModel.OrderByDescending 
                        ? query.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.Name) 
                        : query.OrderByDescending(x => x.IsDefault).ThenBy(x => x.Name);
                case nameof(BatchListItemModel.CreatedBy):
                    return batchSortModel.OrderByDescending 
                        ? query.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.CreatedByLoginName) 
                        : query.OrderByDescending(x => x.IsDefault).ThenBy(x => x.CreatedByLoginName);
                case nameof(BatchListItemModel.Owner):
                    return batchSortModel.OrderByDescending 
                        ? query.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.OwnerLoginName) 
                        : query.OrderByDescending(x => x.IsDefault).ThenBy(x => x.OwnerLoginName);
                default:
                    return batchSortModel.OrderByDescending 
                        ? query.OrderByDescending(x => x.IsDefault).ThenByDescending(x => x.DateCreated) 
                        : query.OrderByDescending(x => x.IsDefault).ThenBy(x => x.DateCreated);
            }
        }

        protected override BatchListModel Handle(Request request)
        {
            return ConvertToList(request.User ?? _mediator.CurrentUser(), request.BatchSortModel ?? new BatchSortModel());
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            public Request(BatchSortModel batchSortModel = null)
            {
                BatchSortModel = batchSortModel;
            }

            public Request(User user, BatchSortModel batchSortModel = null)
            {
                BatchSortModel = batchSortModel;
                User = user;
            }

            public BatchSortModel BatchSortModel { get; }
            public User User { get; }
        }
    }
}