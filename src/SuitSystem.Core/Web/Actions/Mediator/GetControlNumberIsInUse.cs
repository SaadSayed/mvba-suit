using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetControlNumberIsInUse : RequestHandler<GetControlNumberIsInUse.Request, bool>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetControlNumberIsInUse(
            IRepository repository)
        {
            _repository = repository;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var isInUse = _repository.ExecuteScalar(new CountCasesWithControlNumberScalarQuery(controlNumber)) > 0;
            return isInUse;
        }

        protected override bool Handle(Request request)
        {
            return ControlNumberIsInUse(request.ControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(string controlNumber)
            {
                ControlNumber = controlNumber;
            }

            public string ControlNumber { get; }
        }
    }
}