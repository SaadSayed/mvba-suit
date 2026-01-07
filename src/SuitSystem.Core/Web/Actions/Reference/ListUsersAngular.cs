using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListUsersAngular : RequestHandler<ListUsersAngular.Request, ListModel<UserListItemAngularModel>>
    {
        public static readonly string InactiveUserText = "Departed";
        // ReSharper disable once MemberCanBePrivate.Global
        public static readonly string ActiveUserText = "Active";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUsersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<UserListItemAngularModel> GetUsers(bool includeInactive)
        {
            var users = _mediator.Send(new GetAllUsersResolveAliases.Request(x => x.DisplayName, false)).Result
                .Where(x => x.Active || includeInactive)
                .Select(x => GetUserListItemModel(includeInactive, x))
                .ToList();
            return new ListModel<UserListItemAngularModel>(users);
        }

        private static UserListItemAngularModel GetUserListItemModel(bool includeInactive, User x)
        {
            return new UserListItemAngularModel
            {
                Id = x.Id.ToString(),
                Key = x.Key,
                Name = includeInactive ? $"{x.DisplayName} - {x.Office.Name} ({(x.Active ? ActiveUserText : InactiveUserText)})" : $"{x.DisplayName} - {x.Office.Name}",
                PreferredName = x.PreferredName,
                MiddleName = x.MiddleName
            };
        }

        protected override ListModel<UserListItemAngularModel> Handle(Request request)
        {
            return GetUsers(request.IncludeInactive);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<UserListItemAngularModel>>
        {
            public Request(bool includeInactive)
            {
                IncludeInactive = includeInactive;
            }

            public bool IncludeInactive { get; }
        }
    }
}