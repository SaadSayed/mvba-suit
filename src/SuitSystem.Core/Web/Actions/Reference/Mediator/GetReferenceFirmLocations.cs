using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetReferenceFirmLocations : RequestHandler<GetReferenceFirmLocations.Request, IList<RavenReferenceFirmLocation>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [DebuggerStepThrough]
        public GetReferenceFirmLocations(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IList<RavenReferenceFirmLocation> Get(string firmControlNumber)
        {
            if (firmControlNumber is null)
            {
                throw new ArgumentNullException(nameof(firmControlNumber));
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository.Query<RavenReferenceFirmLocation, ReferenceFirmLocationSearchIndex>(session)
                    .Where(x => x.ReferenceFirmControlNumber == firmControlNumber);
                var result = session.GetAllFrom(query)
                    .ToList();
                return result;
            }
        }

        protected override IList<RavenReferenceFirmLocation> Handle(Request request)
        {
            return Get(request.FirmControlNumber);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenReferenceFirmLocation>>
        {
            public Request(string firmControlNumber)
            {
                FirmControlNumber = firmControlNumber;
            }

            public string FirmControlNumber { get; }
        }
    }
}