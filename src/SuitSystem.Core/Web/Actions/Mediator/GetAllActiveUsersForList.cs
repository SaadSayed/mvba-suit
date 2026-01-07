using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllActiveUsersForList : RequestHandler<GetAllActiveUsersForList.Request, List<RavenUser>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllActiveUsersForList(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<RavenUser> GetActiveUsers()
        {
            IEnumerable<RavenUser> users;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenUser, UserSearchIndex>(session)
                    .Where(x => x.Active)
                    .OrderBy(x => x.DisplayName)
                    .Where(x => null == x.Alias);
                users = query.ToList();
            }
            return users;
        }

        protected override List<RavenUser> Handle(Request request)
        {
            var enumerable = GetActiveUsers();
            if (!(request.OrderBy is null))
            {
                enumerable = enumerable.OrderBy(request.OrderBy);
            }

            return enumerable.ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<RavenUser>>
        {
            public Func<RavenUser, object> OrderBy { get; }

            /// <summary>
            /// </summary>
            /// <param name="orderBy">defaults to DisplayName</param>
            public Request(Func<RavenUser, object> orderBy = null)
            {
                OrderBy = orderBy;
            }
        }
    }
}