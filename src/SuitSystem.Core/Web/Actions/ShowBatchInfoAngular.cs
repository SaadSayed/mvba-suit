using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ShowBatchInfoAngular : RequestHandler<ShowBatchInfoAngular.Request, BatchInfoModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ShowBatchInfoAngular(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private BatchInfoModel Show(Request request)
        {
            var user = _mediator.CurrentUser();
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var batches = _ravenDbRepository.Query<RavenBatch>(session)
                    .Where(x => x.OwnerLoginName == user.LoginName &&
                                x.EnterprisePropertyAccountIds.Any(y => y.In(request.EnterprisePropertyAccountIds)))
                    .ToList();

                var propertyAccounts = new List<PropertyAccountWithBatchModel>();
                foreach (var enterprisePropertyAccountId in request.EnterprisePropertyAccountIds)
                {
                    var id = enterprisePropertyAccountId;
                    var batchAccounts = batches.Where(x => x.EnterprisePropertyAccountIds.Contains(id)).ToList();
                    if (batchAccounts.Any())
                    {
                        propertyAccounts.Add(new PropertyAccountWithBatchModel(enterprisePropertyAccountId, batchAccounts.Select(x => x.Name).ToList()));
                    }
                }

                return new BatchInfoModel
                {
                    BatchPropertyAccounts = propertyAccounts
                };
            }
        }

        protected override BatchInfoModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchInfoModel
                {
                    Alert = alert
                };
            }
            return Show(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchInfoModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        }
    }
}