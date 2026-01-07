using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyOwnersForDownload : RequestHandler<GetPropertyOwnersForDownload.Request, IEnumerable<SubstantialListOwner>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyOwnersForDownload(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<SubstantialListOwner> Get(SubstantialListQueryModel queryModel, int propertyOwnerCount, IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            HashSet<string> subjurisdictionKeys = null;
            if (queryModel.SelectSubjurisdictions && queryModel.SubjurisdictionKeys.Count < queryModel.Jurisdiction.Subjurisdictions.Count)
            {
                subjurisdictionKeys = queryModel.SubjurisdictionKeys.ToHashSet();
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var rows = GetPropertyOwners(session, queryModel, subjurisdictionKeys, PropertyOwnersUsage.SubstantialListDownload, selectedEnterprisePropertyAccountIds).Take(propertyOwnerCount);
                foreach (var row in rows.Select(GetSubstantialListOwner))

                {
                    yield return row;
                }
            }
        }

        private SubstantialListOwner GetSubstantialListOwner(PropertyOwnerSearchModel x)
        {
            return new SubstantialListOwner
            {
                Name = x.OwnerName,
                Address = x.OwnerAddress,
                BaseTax = x.BaseTax,
                TotalDue = x.TotalDue,
                FilteredPropertyAccountCount = x.FilteredPropertyAccountCount,
                UnmatchedPropertyAccountCountForCriteria = x.TotalPropertyAccountCount - x.FilteredPropertyAccountCount,
                PropertyAccounts = x.PropertyAccounts
                    .Select(y => _mediator.Send(new ConvertToSubstantialListAccount.Request(y)).Result)
                    .ToList()
            };
        }

        private IEnumerable<PropertyOwnerSearchModel> GetPropertyOwners(DocumentSessionQueryWrapper querySession, SubstantialListQueryModel queryModel, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, PropertyOwnersUsage usage, [CanBeNull] IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
        {
            var rows = _mediator.Send(new QueryPropertyOwnerData.Request(querySession, queryModel, subjurisdictionKeys, usage, selectedEnterprisePropertyAccountIds)).Result.Select(x => x.Item1);
            return queryModel.SortBy == Option_SortBy.Name
                ? rows.OrderBy(x => x.OwnerName)
                : rows.OrderByDescending(x => x.TotalDue).ThenBy(x => x.OwnerName);
        }

        protected override IEnumerable<SubstantialListOwner> Handle(Request request)
        {
            return Get(request.QueryModel, request.PropertyOwnerCount, request.SelectedEnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<SubstantialListOwner>>
        {
            public Request(SubstantialListQueryModel queryModel, int propertyOwnerCount, IReadOnlyCollection<string> selectedEnterprisePropertyAccountIds)
            {
                QueryModel = queryModel;
                PropertyOwnerCount = propertyOwnerCount;
                SelectedEnterprisePropertyAccountIds = selectedEnterprisePropertyAccountIds;
            }

            public SubstantialListQueryModel QueryModel { get; }
            public int PropertyOwnerCount { get; }
            public IReadOnlyCollection<string> SelectedEnterprisePropertyAccountIds { get; }
        }
    }
}