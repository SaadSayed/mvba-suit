using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCauseListControlNumberIsInUse : RequestHandler<GetCauseListControlNumberIsInUse.Request, bool>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCauseListControlNumberIsInUse(
            IRepository repository)
        {
            _repository = repository;
        }

        private bool CauseListControlNumberIsInUse(string causeListControlNumber)
        {
            var isInUse = _repository.ExecuteScalar(new CountCasesWithCauseListControlNumberScalarQuery(causeListControlNumber)) > 0;
            return isInUse;
        }

        protected override bool Handle(Request request)
        {
            return CauseListControlNumberIsInUse(request.CauseListControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(string causeListControlNumber)
            {
                CauseListControlNumber = causeListControlNumber;
            }

            public string CauseListControlNumber { get; set; }
        }
    }
}