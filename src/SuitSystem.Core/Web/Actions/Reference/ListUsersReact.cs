using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListUsersReact : RequestHandler<ListUsersReact.Request, ReactResponseListModel<UserReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUsersReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<UserReactModel> GetUsers(bool includeInactive)
        {
            var users = _mediator.Send(new GetAllUsersResolveAliases.Request(x => x.DisplayName, false)).Result
                .Where(x => x.Active || includeInactive)
                .Select(x => _mediator.Send(new ConvertToUserReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<UserReactModel>(users, Alert.Empty());
        }

        protected override ReactResponseListModel<UserReactModel> Handle(Request request)
        {
            return GetUsers(request.IncludeInactive);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<UserReactModel>>
        {
            public Request(bool includeInactive)
            {
                IncludeInactive = includeInactive;
            }

            public bool IncludeInactive { get; }
        }
    }
}