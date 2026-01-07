using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllUsAttorneys : RequestHandler<GetAllUsAttorneys.Request, List<USAttorney>>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllUsAttorneys(
            IRepository repository)
        {
            _repository = repository;
        }

        private IEnumerable<USAttorney> GetUsAttorneys()
        {
            return _repository
                .GetAll<USAttorney>();
        }

        protected override List<USAttorney> Handle(Request request)
        {
            return GetUsAttorneys().ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<USAttorney>>
        {
        }
    }
}