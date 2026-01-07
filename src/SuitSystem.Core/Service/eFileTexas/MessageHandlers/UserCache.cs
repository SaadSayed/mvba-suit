using System.Collections.Generic;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class UserCache : KeyedEntityCache<User>
    {
        internal UserCache(IMediator mediator, bool fetchMissing = true, bool resolveAlias = true)
            : base(
                id => mediator.Send(new GetUserByIdResolveAlias.Request(id, resolveAlias)).Result,
                key => mediator.Send(new TryGetUserByKeyResolveAlias.Request(key, resolveAlias)).Result,
                () => mediator.Send(new GetAllUsersResolveAliases.Request(ignoreCache:true)).Result,
                fetchMissing)
        {
        }

        public UserCache(IEnumerable<User> users, IMediator mediator, bool fetchMissing = false, bool resolveAlias = true, bool hasAll = false)
            : base(users,
                id => mediator.Send(new GetUserByIdResolveAlias.Request(id, resolveAlias)).Result,
                key => mediator.Send(new TryGetUserByKeyResolveAlias.Request(key, resolveAlias)).Result,
                () => mediator.Send(new GetAllUsersResolveAliases.Request(ignoreCache:true)).Result,
                fetchMissing,
                hasAll)
        {
        }
    }
}