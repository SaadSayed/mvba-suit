using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ValidateBeforeReactivatingTracts : RequestHandler<ValidateBeforeReactivatingTracts.Request, Alert>
    {
        private static Alert Validate(SaleTract saleTract)
        {
            var tract = saleTract.Tract;
            if (!tract.Case.HasJudgment)
            {
                return Alert.Failure($"Add judgment date to case {tract.Case.GetCaseNumber()} that the tract is associated with before you can reactivate the tract.");
            }

            if (tract.Inactive)
            {
                return Alert.Failure("The tract has already been dismissed/released.");
            }

            if (tract.Case.Inactive)
            {
                return Alert.Failure("The case that the tract is associated with has already been dismissed/released.");
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Validate(request.SaleTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SaleTract saleTract)
            {
                SaleTract = saleTract;
            }

            public SaleTract SaleTract { get; }
        }
    }
}