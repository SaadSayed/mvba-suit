using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListUserPreferences : RequestHandler<ListUserPreferences.Request, ReactResponseListModel<UserPreferenceReactModel>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUserPreferences(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private IEnumerable<UserPreferenceReactModel> GetList(string user)
        {
            List<RavenUserPreference> ravenUserPreferences;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenUserPreference, UserPreferenceSearchIndex>(session)
                    .Where(x=>x.User == user);
                ravenUserPreferences = session.GetAllFrom(query)
                    .ToList();
            }

            return ravenUserPreferences
                .Select(x=>_mediator.Send(new ConvertToUserPreferenceReactModel.Request(x)).Result)
                .ToList();
        }

        protected override ReactResponseListModel<UserPreferenceReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<UserPreferenceReactModel>(null, alert);
            }
            if (request.User.Trim().Length == 0)
            {
                return new ReactResponseListModel<UserPreferenceReactModel>(null, Alert.Failure("User key is empty."));
            }

            var items = GetList(request.User).ToList();
            return new ReactResponseListModel<UserPreferenceReactModel>(items, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<UserPreferenceReactModel>>
        {
            public Request([NotNull] string user)
            {
                User = user;
            }

            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string User { get; }
        }
    }
}