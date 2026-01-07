using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyPropertyAccountByIdReact : RequestHandler<DeleteBankruptcyPropertyAccountByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;
        private readonly IBankruptcyPropertyAccountEventsUpdateHandler _updateHandler;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyPropertyAccountByIdReact(
            ISaveService saveService,
            IBankruptcyPropertyAccountEventsUpdateHandler updateHandler,
            IMediator mediator)
        {
            _saveService = saveService;
            _updateHandler = updateHandler;
            _mediator = mediator;
        }

        private Alert Delete(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {

            var tract = bankruptcyPropertyAccount.BankruptcyTract;
            var notification = _saveService.Delete<BankruptcyPropertyAccount>(bankruptcyPropertyAccount.Id);
            if (notification.IsSuccess())
            {
                foreach (var claim in bankruptcyPropertyAccount.BankruptcyClaims.ToList())
                {
                    claim.Claimant.RemoveBankruptcyClaim(claim);
                    claim.BankruptcyCaseEvent.RemoveBankruptcyClaim(claim);
                    _mediator.DeleteFromSqlServer(claim);
                }
                tract.BankruptcyPropertyAccounts.Remove(bankruptcyPropertyAccount);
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
            if (bankruptcyPropertyAccount.BankruptcyClaims.Any())
            {
                if (!_mediator.CurrentUserPermissions().IsAdmin)
                {
                    return Alert.Failure("Cannot delete the Property Account as Claims have been generated for this Property Account.");
                }
                // is admin
                if (!request.AdminApprovedDeleteKnowingThereAreClaims)
                {
                    return Alert.Failure("Cannot delete the Property Account as Claims have been generated for this Property Account.");
                }
            }

            var trackerAction = DomainEntityOperation.Delete;
            var snapshot = _updateHandler.BeforeAction(bankruptcyPropertyAccount.Id, trackerAction);
            var result = Delete(bankruptcyPropertyAccount);
            if (result.IsSuccess())
            {
                _updateHandler.AfterAction(bankruptcyPropertyAccount.Id, snapshot, trackerAction);
            }

            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string id, bool adminApprovedDeleteKnowingThereAreClaims = false)
            {
                Id = id;
                AdminApprovedDeleteKnowingThereAreClaims = adminApprovedDeleteKnowingThereAreClaims;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string Id { get; set; }
            public bool AdminApprovedDeleteKnowingThereAreClaims { get; }
        }
    }
}