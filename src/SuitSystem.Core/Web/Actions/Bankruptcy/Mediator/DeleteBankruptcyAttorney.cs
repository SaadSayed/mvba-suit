using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyAttorney : RequestHandler<DeleteBankruptcyAttorney.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyAttorney(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(int id)
        {
            var attorney = _mediator.GetBankruptcyAttorney(id);
            var @case = attorney.BankruptcyCase;

            attorney.RepresentedParties.ForEach(x => x.Attorneys.Remove(attorney));
            attorney.RepresentedParties.Clear();
            var result = _saveService.Delete<BankruptcyAttorney>(id);
            if (result.IsSuccess())
            {
                @case.Attorneys.Remove(attorney);
                _mediator.SaveToSqlServer(@case);
            }

            return result;
        }

        protected override Alert Handle(Request request)
        {
            return Delete(request.BankruptcyAttorneyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }

            public int BankruptcyAttorneyId { get; }
        }
    }
}