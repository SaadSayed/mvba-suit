using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionByKey : RequestHandler<GetJurisdictionByKey.Request, Jurisdiction>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionByKey(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        private Jurisdiction LoadJurisdiction(string jurisdictionKey)
        {
            if (jurisdictionKey.IsNullOrEmpty(true))
            {
                return null;
            }

            if (!jurisdictionKey.StartsWith("L"))
            {
                return null;
            }

            var result = _repository.Get(new GetObjectByKey<Jurisdiction>(jurisdictionKey));
            return result;
        }

        protected override Jurisdiction Handle(Request request)
        {
            return LoadJurisdiction(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Jurisdiction>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}