using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyTractByIdReact : RequestHandler<DeleteBankruptcyTractByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;
        private readonly IBankruptcyTractEventsUpdateHandler _updateHandler;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyTractByIdReact(
            IMediator mediator,
            ISaveService saveService,
            IBankruptcyTractEventsUpdateHandler updateHandler)
        {
            _mediator = mediator;
            _saveService = saveService;
            _updateHandler = updateHandler;
        }

        private Alert Delete(BankruptcyTract bankruptcyTract, bool requestAdminApprovedDeleteKnowingThereAreClaims)
        {
            var @case = bankruptcyTract.BankruptcyCase;

            var propertyAccountIds = bankruptcyTract.BankruptcyPropertyAccounts.Select(x => x.Id).ToList();
            var claims = bankruptcyTract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyClaims).ToList();
            var notification = _saveService.Delete<BankruptcyTract>(bankruptcyTract.Id);
            if (notification.IsSuccess())
            {
                foreach (var claim in claims)
                {
                    claim.Claimant.RemoveBankruptcyClaim(claim);
                    claim.BankruptcyCaseEvent.RemoveBankruptcyClaim(claim);
                    _mediator.DeleteFromSqlServer(claim);
                }

                @case.BankruptcyTracts.Remove(bankruptcyTract);

                foreach (var propertyAccountId in propertyAccountIds)
                {
                    _saveService.ExecuteNonQuery(new DeleteBankruptcyPropertyAccountStatistics(@case.Id, propertyAccountId));
                }

                _mediator.SaveToSqlServer(@case);
            }

            return notification.BuildAlert<BankruptcyTract>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            if (bankruptcyTract.BankruptcyPropertyAccounts.Any(x => x.BankruptcyClaims.Any()))
            {
                if (!_mediator.CurrentUserPermissions().IsAdmin)
                {
                    return Alert.Failure("Cannot delete the tract as claims have been generated for this tract.");
                }

                // is admin, did they approve the delete knowing there are claims?
                if (!request.AdminApprovedDeleteKnowingThereAreClaims)
                {
                    return Alert.Failure("Cannot delete the tract as claims have been generated for this tract.");
                }
            }

            var trackerAction = DomainEntityOperation.Delete;
            var snapshot = _updateHandler.BeforeAction(bankruptcyTract.Id, trackerAction);
            var result = Delete(bankruptcyTract, request.AdminApprovedDeleteKnowingThereAreClaims);
            if (result.IsSuccess())
            {
                _updateHandler.AfterAction(bankruptcyTract.Id, snapshot, trackerAction);
            }

            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string id, bool adminApprovedDeleteKnowingThereAreClaims=false)
            {
                Id = id;
                AdminApprovedDeleteKnowingThereAreClaims = adminApprovedDeleteKnowingThereAreClaims;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Id { get; set; } = null;
            public bool AdminApprovedDeleteKnowingThereAreClaims { get; set; } = false;
        }
    }
}