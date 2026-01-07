using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class AddSuitCaseToCaseSet : RequestHandler<AddSuitCaseToCaseSet.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitCaseToCaseSet(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            return AddSuitCaseToSetting.AddCaseToWorkingSetContainer<CaseSet>(_saveService, _mediator, request.WorkingSet, request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(WorkingSet workingSet, Case @case)
            {
                WorkingSet = workingSet;
                Case = @case;
            }

            public WorkingSet WorkingSet { get; }
            public Case Case { get; }
        }
    }
}