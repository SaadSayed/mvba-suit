using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseById : RequestHandler<GetSuitCaseById.Request, Case>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override Case Handle(Request request)
        {
            return _repository
                .Get<Case>(request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Case>
        {
            public Request(int caseId)
            {
                CaseId = caseId;
            }

            public int CaseId { get; }
        }
    }
}