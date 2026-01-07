using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetClerkByCountyAndType : RequestHandler<GetClerkByCountyAndType.Request, Clerk>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetClerkByCountyAndType(
            IRepository repository)
        {
            _repository = repository;
        }

        private Clerk Get(County county, ClerkType clerkType)
        {
            var clerk = _repository.GetAll(new GetClerksByType(clerkType))
                .SingleOrDefault(x => x.County == county);
            return clerk;
        }

        protected override Clerk Handle(Request request)
        {
            return Get(request.County, request.ClerkType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Clerk>
        {
            public Request(County county, ClerkType clerkType)
            {
                County = county;
                ClerkType = clerkType;
            }

            public County County { get; }

            public ClerkType ClerkType { get; }
        }
    }
}