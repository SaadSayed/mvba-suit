using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateStateCourt : RequestHandler<PopulateStateCourt.Request, Alert>
    {
        private static Alert Populate(IHavePopulateStateCourtFields source, StateCourt stateCourt)
        {
            if (!source.IsValid<StateCourt>(out var alert))
            {
                return alert;
            }

            stateCourt.CourtNumber = source.CourtNumber;
            // ReSharper disable once PossibleNullReferenceException
            stateCourt.CourtType = CourtType.GetFor(source.CourtTypes.SelectedValue.Key); // checked
            stateCourt.Inactive = false;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.StateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateStateCourtFields source, StateCourt stateCourt)
            {
                Source = source;
                StateCourt = stateCourt;
            }

            public IHavePopulateStateCourtFields Source { get; }
            public StateCourt StateCourt { get; }
        }
    }
}