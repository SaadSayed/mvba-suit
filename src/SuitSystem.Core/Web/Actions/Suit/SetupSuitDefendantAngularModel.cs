using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSuitDefendantAngularModel : RequestHandler<SetupSuitDefendantAngularModel.Request, DefendantAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitDefendantAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DefendantAngularModel Get(RavenSuitCase suitCase)
        {
            var defendantModel = _mediator.Send(new ConvertToSuitCaseDefendantModel.Request(suitCase)).Result;
            return defendantModel;
        }

        protected override DefendantAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DefendantAngularModel
                {
                    Alert = alert
                };
            }
            var suitCase = _mediator.TryGetSuitCaseFromRavenDb(request.CaseId);
            if (suitCase is null)
            {
                return new DefendantAngularModel
                {
                    Alert = Alert.Failure("Could not find case " + request.CaseId + " in RavenDB.")
                };
            }
            return Get(suitCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DefendantAngularModel>
        {
            public Request(string caseId)
            {
                CaseId = caseId;
            }

            [TsNotNull, NotNull]
            public string CaseId { get; }
        }
    }
}