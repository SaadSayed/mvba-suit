using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
	public sealed class DeactivateMultipleSuitCaseTracts : RequestHandler<DeactivateMultipleSuitCaseTracts.Request, Alert>
	{

		public const string TractCannotBeDeactivatedAsItIsInSaleErrorMessage = "Tract{0} cannot be deactivated as it is in the following sale(s): {1}";

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public DeactivateMultipleSuitCaseTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private Alert DeactivateTracts(ICollection<int> selectedTractIds)
		{
			var notification = new Notification();
			Case @case = null;
			foreach (var tractId in selectedTractIds)
			{
				var (tract, tractAlert) = _mediator.TryGetTractOrAlert(tractId.ToString());
                if (tract is null)
                {
                    return tractAlert;
                }
				if (@case is null)
				{
					@case = tract.Case;
				}
				var result = DeactivateTract(tract, selectedTractIds.Count > 1);
				notification.Add(result);
			}

			if (!(@case is null))
			{
				var tractsForCase = @case.Tracts.ToList();
				tractsForCase.NormalizeDisplayOrderNumbers();
				foreach (var tract in tractsForCase)
				{
					_mediator.SaveToSqlServer(tract);
				}
			}
			var successMessageText = selectedTractIds.Count > 1 ? "Selected tracts were successfully deactivated" : "Tract was successfully deactivated";
			return notification.ToAlert(successMessageText);
		}

		private Notification DeactivateTract(Tract tract, bool processingMultiple)
		{
			if (tract.Inactive)
			{
				return Notification.InfoFor($"Tract{(processingMultiple ? tract.AccountNumber + " " : "")} has already been deactivated");
			}
			var user = _mediator.CurrentUser();
			var tractsWithSales = tract.SaleTracts.Where(x => x.Status == TractSaleStatus.SalePending).ToList();
			if (tractsWithSales.Any())
			{
				var description = processingMultiple ? tract.AccountNumber+" " : "";
				return Notification.ErrorFor(TractCannotBeDeactivatedAsItIsInSaleErrorMessage, description, tract.SaleTracts.GetSaleNames());
			}
			tract.Inactive = true;

			var currentDate = _mediator.CurrentDateTime();

			var caseEvent = new CaseEvent
			{
				CreateDate = currentDate,
				EventDate = currentDate,
				CreatedBy = user,
				Event = SuitCaseEventType.TractDeactivatedInCase,
				LastActionMessage = $"Tract {tract.AccountNumber} deactivated in Case {tract.Case.GetCaseNumber()}",
				Document = DocumentType.None,
				Details = tract.AccountNumber,
				ReferenceId = tract.Id,
				Case = tract.Case
			};
            var result = _mediator.Send(new AddEventToCaseHistory.Request(tract.Case, caseEvent)).Result;
            if (result.Item1)
            {
                var suitLastActions = _mediator.Send(new GetSuitLastActionsForCaseTractEvent.Request(tract, caseEvent)).Result;
                _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, suitLastActions)).Wait();
            }

            return Notification.Empty;
        }

        protected override Alert Handle(Request request)
        {
            return DeactivateTracts(request.TractIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IList<int> TractIds { get; }

            public Request(IList<int> tractIds)
            {
                TractIds = tractIds;
            }
        }

    }
}