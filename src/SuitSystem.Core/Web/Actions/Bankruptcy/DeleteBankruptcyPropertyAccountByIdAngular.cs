using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyPropertyAccountByIdAngular : RequestHandler<DeleteBankruptcyPropertyAccountByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyPropertyAccountByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (bankruptcyPropertyAccount.BankruptcyClaims.Any())
            {
                return Alert.Failure("Cannot delete the property account as claims have been generated for this property account.");
            }

            var tract = bankruptcyPropertyAccount.BankruptcyTract;

            var notification = _saveService.Delete<BankruptcyPropertyAccount>(bankruptcyPropertyAccount.Id);
            if (notification.IsSuccess())
            {
                tract.BankruptcyPropertyAccounts.Remove(bankruptcyPropertyAccount);

                _mediator.SaveToSqlServer(tract);
            }

            return notification.BuildAlert<BankruptcyPropertyAccount>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.Id); // checked

            return Delete(bankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}