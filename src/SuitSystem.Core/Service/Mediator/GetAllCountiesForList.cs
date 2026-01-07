using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllCountiesForList : RequestHandler<GetAllCountiesForList.Request, IList<RavenCounty>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllCountiesForList(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<RavenCounty> GetCounties()
        {
            IEnumerable<RavenCounty> counties;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenCounty>(session);
                counties = query.ToList();
            }

            return counties.ToList();
        }

        protected override IList<RavenCounty> Handle(Request request)
        {
            var ravenCounties = GetCounties();
            var orderedCounties = request.OrderBy is null 
                ? ravenCounties.OrderBy(x=>x.Name) 
                : ravenCounties.OrderBy(request.OrderBy);
            return orderedCounties.ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenCounty>>
        {
            public Request(Func<RavenCounty, object> orderBy = null)
            {
                OrderBy = orderBy;
            }

            public Func<RavenCounty, object> OrderBy { get; }
        }
    }
}