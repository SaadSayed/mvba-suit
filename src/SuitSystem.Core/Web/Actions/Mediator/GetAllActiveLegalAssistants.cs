using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllActiveLegalAssistants : RequestHandler<GetAllActiveLegalAssistants.Request, IList<User>>
    {

        private readonly IRepository _repository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllActiveLegalAssistants(
            IRepository repository, 
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }
        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<User>>
        {
            public Func<User, object> OrderBy { get; }
            public User Include { get; }

            public Request(Func<User, object> orderBy = null, User include = null)
            {
                OrderBy = orderBy;
                Include = include;
            }
        }

        protected override IList<User> Handle(Request request)
        {
            var legalAssistantLookup = _mediator.Send(new GetAllLegalAssistants.Request()).Result.ToDictionary(x => x.Key);
            var enumerable = GetAllActiveUsers().Where(x => legalAssistantLookup.ContainsKey(x.Key));
            if (!(request.Include is null))
            {
                enumerable = enumerable.Concat(new []{_mediator.Send(new ResolveUserAlias.Request(request.Include)).Result})
                    .Distinct();
            }
            if (!(request.OrderBy is null))
            {
                enumerable = enumerable.OrderBy(request.OrderBy);
            }
            return enumerable.ToList();
        }

        private IEnumerable<User> GetAllActiveUsers()
        {
            return _repository
                .GetAll<User>()
                .Where(x=>x.Active)
                .Where(x => x.Alias is null);
        }
    }
}