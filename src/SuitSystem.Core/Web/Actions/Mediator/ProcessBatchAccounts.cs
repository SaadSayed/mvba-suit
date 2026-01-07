using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ProcessBatchAccounts : RequestHandler<ProcessBatchAccounts.Request, BatchPropertyAccountsScanModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public ProcessBatchAccounts(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRepository repository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _repository = repository;
        }

        private BatchPropertyAccountsScanModel LoadAccounts(IEnumerable<string> propertyAccountIds, UserCache userCache)
        {
            var model = new BatchPropertyAccountsScanModel();
            List<EnterprisePropertyAccount> propertyAccounts;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<EnterprisePropertyAccount, PropertyAccountIndex>(session)
                    .Where(x => x.EnterprisePropertyAccountId.In(propertyAccountIds))
                    .OfType<EnterprisePropertyAccount>();
                propertyAccounts = session.GetAllFrom(query, uint.MaxValue).ToList();
            }

            var queryModel = new SubstantialListQueryModel();
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            foreach (var propertyAccountId in propertyAccountIds)
            {
                var propertyAccount = propertyAccounts.FirstOrDefault(x => x.EnterprisePropertyAccountId == propertyAccountId);

                if (propertyAccount is null)
                {
                    model.MissingPropertyAccountIds.Add(propertyAccountId);
                    continue;
                }

                var jurisdiction = jurisdictionCache.Get(propertyAccount.JurisdictionKey);
                var resultModel = _mediator.Send(new ConvertEnterprisePropertyAccountToPropertyAccountSearchAngularModel.Request(propertyAccount, jurisdiction, new HashSet<string>(), queryModel, userCache, subjurisdictionCache)).Result;
                resultModel.ExistingCases = _repository.GetAll(new GetMultipleDomainEntitiesByEnterprisePropertyAccountId<TractPropertyAccount>(propertyAccountId))
                    .Select(account => account.Tract).Select(x => x.Case).Distinct()
                    .Select(x =>
                    {
                        var keyValue = new KeyValue
                        {
                            Id = x.Id,
                            Key = x.Inactive ? "inactive" : "active",
                            Value = $"{x.GetCaseNumber()} ({x.SuitType.Description})"
                        };
                        return keyValue;
                    })
                    .OrderBy(x => x.Key) // active suits first
                    .ToList();
                model.PropertyAccounts.Add(resultModel);
            }

            return model;
        }

        protected override BatchPropertyAccountsScanModel Handle(Request request)
        {
            return LoadAccounts(request.PropertyAccountIds, request.UserCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchPropertyAccountsScanModel>
        {
            public Request(IEnumerable<string> propertyAccountIds, UserCache userCache)
            {
                PropertyAccountIds = propertyAccountIds;
                UserCache = userCache;
            }

            public IEnumerable<string> PropertyAccountIds { get; }
            public UserCache UserCache { get; }
        }
    }

    public class BatchPropertyAccountsScanModel
    {
        public List<PropertyAccountSearchResultAngularModel> PropertyAccounts { get; set; } = new List<PropertyAccountSearchResultAngularModel>();
        public List<string> MissingPropertyAccountIds { get; set; } = new List<string>();
    }
}