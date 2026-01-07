using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class DismissMultipleSuitCaseDefendants : RequestHandler<DismissMultipleSuitCaseDefendants.Request, Alert>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public DismissMultipleSuitCaseDefendants(
            IRepository repository)
        {
            _repository = repository;
        }

        private Alert DeactivateDefendants(ICollection<Defendant> selectedDefendants)
        {
            var notification = new Notification();
            Case @case = null;
            foreach (var defendant in selectedDefendants)
            {
                if (@case is null)
                {
                    @case = defendant.Case;
                }

                var result = Dismiss(defendant);
                notification.Add(result);
            }

            if (!(@case is null) && notification.IsValid)
            {
                var caseDefendants = @case.Defendants.ToList();
                var orderNumbersBefore = caseDefendants.Select(x => x.DisplayOrderNumber).ToList();
                caseDefendants.NormalizeDisplayOrderNumbers();
                for (var index = 0; index < caseDefendants.Count; index++)
                {
                    var defendant = caseDefendants[index];
                    if (defendant.DisplayOrderNumber == orderNumbersBefore[index])
                    {
                        continue;
                    }

                    _repository.SaveOrUpdate(defendant); // don't perform validation here otherwise errors for other defendants confuse the user
                }
            }

            var successMessageText = selectedDefendants.Count > 1 ? "Selected defendants were successfully deactivated" : "Defendant was successfully deactivated";
            return notification.ToAlert(successMessageText);
        }

        private Notification Dismiss(Defendant defendant)
        {
            defendant.ServiceAddress = defendant.GetNonNullServiceAddress();
            if (defendant.Inactive)
            {
                return Notification.ErrorFor("{0} has already been dismissed/released", defendant.Name);
            }

            defendant.Inactive = true;
            _repository.SaveOrUpdate(defendant); // use non-validating save, we don't care if there's something wrong with the defendant when we're dismissing them.

            return Notification.Empty;
        }

        protected override Alert Handle(Request request)
        {
            return DeactivateDefendants(request.Defendants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(params Defendant[] defendants)
            {
                Defendants = defendants;
            }
            public Request(IList<Defendant> defendants)
            {
                Defendants = defendants;
            }

            public IList<Defendant> Defendants { get; }
        }
    }
}