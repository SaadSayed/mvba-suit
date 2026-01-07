using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ChangeBankruptcyTractIsActive : RequestHandler<ChangeBankruptcyTractIsActive.Request, Alert>
    {
        private readonly IBankruptcyTractEventsUpdateHandler _updateHandler;
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ChangeBankruptcyTractIsActive(
            IBankruptcyTractEventsUpdateHandler updateHandler,
            IMediator mediator)
        {
            _updateHandler = updateHandler;
            _mediator = mediator;
        }

        private Alert Update(BankruptcyTract tract, bool requestIsActive)
        {

            if (requestIsActive)
            {
                var activeCasePropertyAccountEnterpriseIdLookup = tract.BankruptcyCase.ActiveTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts)
                    .Where(x => !x.Inactive)
                    .Where(x => !(x.EnterprisePropertyAccountId is null))
                    .Select(x => x.EnterprisePropertyAccountId)
                    .ToHashSet();

                if (tract.BankruptcyPropertyAccounts.Select(x => x.EnterprisePropertyAccountId).Any(activeCasePropertyAccountEnterpriseIdLookup.Contains))
                {
                    return Alert.Failure("Cannot Reactivate because the bankruptcy already has a Property Account with a Dataload Account Id from this Tract.");
                }
            }

            var stateBefore = tract.Inactive;
            tract.Inactive = !requestIsActive;
            var stateChanged = stateBefore != tract.Inactive;
            if (stateChanged)
            {
                tract.DisplayOrderNumber = tract.BankruptcyCase.BankruptcyTracts.Count + 1;
                // When an active one is set to inactive
                //
                //     set the newly inactive one's priority number to be last in the list
                //     then normalize

                // When an inactive one is set to active
                //
                //     Change the priority number to be last in the list
                //     then normalize
            }

            var result = _mediator.SaveToSqlServer(tract);
            if (!result.IsSuccess())
            {
                return result;
            }

            if (stateChanged)
            {
                NormalizeDisplayOrderNumbers(tract.BankruptcyCase.BankruptcyTracts);
            }
            return Alert.Success("Bankruptcy Tract was "+(requestIsActive ? "reactivated" : "deactivated") +".");
        }

        private void NormalizeDisplayOrderNumbers(IList<BankruptcyTract> allItems)
        {
            // the new item should have a DisplayOrderNumber greater than existing active ones
            // and less than the lowest DisplayOrderNumber of inactive ones
            var ids = allItems
                .OrderBy(x => x.Inactive ? 1 : 0) // <------
                .ThenBy(x => x.DisplayOrderNumber)
                .Select(x => x.Id.ToString())
                .ToList();

            _mediator.Send(new NormalizeBankruptcyTractDisplayOrderNumbersReact.Request
            {
                SortOrder = ids
            }).Wait();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tract = _mediator.GetBankruptcyTract(request.Id); // checked
            if (request.IsActive && !tract.Inactive)
            {
                return Alert.Failure("Bankruptcy Tract is already active.");
            }

            if (!request.IsActive && tract.Inactive)
            {
                return Alert.Failure("Bankruptcy Tract is already inactive.");
            }

            var trackerAction = request.IsActive ? DomainEntityOperation.Reactivate : DomainEntityOperation.Deactivate;
            var snapshot = _updateHandler.BeforeAction(tract.Id, trackerAction);
            var result = Update(tract, request.IsActive);
            if (result.IsSuccess())
            {
                _updateHandler.AfterAction(tract.Id, snapshot, trackerAction);
            }

            return result;
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}