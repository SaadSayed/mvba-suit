using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetStateCourtAngular : RequestHandler<GetStateCourtAngular.Request, StateCourtAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetStateCourtAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private StateCourtAngularModel Edit(StateCourt stateCourt)
        {
            var model = _mediator.Send(new ConvertToStateCourtAngularModel.Request(stateCourt)).Result;
            return model;
        }

        protected override StateCourtAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new StateCourtAngularModel
                {
                    Alert = alert
                };
            }
            var stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
            return Edit(stateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<StateCourtAngularModel>
        {
            public Request([NotNull] string stateCourtId)
            {
                StateCourtId = stateCourtId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; }
        }
    }
}