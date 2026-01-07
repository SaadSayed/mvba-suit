using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCurrentUserSettings : RequestHandler<GetCurrentUserSettings.Request, ReactResponseModel<UserSettings>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentUserSettings(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<BatchRow> GetBatchRows(User user)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository
                    .Query<BatchRow, BatchSearchIndex>(session)
                    .Where(x => x.OwnerLoginName == user.LoginName)
                    .ProjectInto<BatchRow>();

                var batchRows = query.ToList();
                return batchRows;
            }
        }

        protected override ReactResponseModel<UserSettings> Handle(Request request)
        {
            var user = _mediator.CurrentUser();
            var batches = GetBatchRows(user);
            var workingSets = _mediator.GetWorkingSetsForUserOrderedByDisplayOrderNumber(user).ToList();
            var userSettings = new UserSettings
            {
                LoginName = user.LoginName,
                UserId = user.Id.ToString(),
                UserDisplayName = user.DisplayName,
                DefaultWorkingSet = new KeyAndDescriptionReactModel(workingSets.FirstOrDefault(x => x.IsCurrent)),
                DefaultBatch = new KeyAndDescriptionReactModel(batches.FirstOrDefault(x => x.IsDefault))
            };
            return new ReactResponseModel<UserSettings>(userSettings, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserSettings>>
        {
        }
    }
}