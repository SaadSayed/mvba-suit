using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class AddSuitCaseToSale : RequestHandler<AddSuitCaseToSale.Request, Alert>
    {
        public static readonly string CaseCannotBeAddedWithoutJudgmentDateToSaleErrorMessage = "Case cannot be added to {0} as the judgment has not been taken.";
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitCaseToSale(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Exec([NotNull] WorkingSet workingSet, [NotNull] Case @case)
        {
            if (!@case.FileDate.HasValue)
            {
                return Alert.Failure(string.Format(AddSuitCaseToSetting.CaseCannotBeAddedWithoutFileDateToWorkingSetErrorMessage, workingSet.Name));
            }

            if (!@case.HasJudgment)
            {
                return Alert.Failure(string.Format(CaseCannotBeAddedWithoutJudgmentDateToSaleErrorMessage, workingSet.Name));
            }

            return AddSuitCaseToSetting.AddCaseToWorkingSetContainer<Sale>(_saveService, _mediator, workingSet, @case);
        }

        protected override Alert Handle(Request request)
        {
            return Exec(request.WorkingSet, request.Case);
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