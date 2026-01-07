using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyAttorneyByIdAngular : RequestHandler<DeleteBankruptcyAttorneyByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyAttorneyByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(int id)
        {
            var alert = _mediator.Send(new DeleteBankruptcyAttorney.Request(id)).Result;
            return alert.BuildAlert<BankruptcyAttorney>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyAttorney = _mediator.GetBankruptcyAttorney(request.BankruptcyAttorneyId); // checked

            return Delete(bankruptcyAttorney.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyAttorney))]
            public string BankruptcyAttorneyId { get; }
        }
    }
}