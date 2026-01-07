using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupSuitTractPropertyAccountAngular : RequestHandler<SetupSuitTractPropertyAccountAngular.Request, BankruptcyPropertyAccountAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupSuitTractPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountAngularModel Setup(Tract tract)
        {
            if (tract.Case.HasJudgment)
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = Alert.Failure("New Property Accounts cannot be added because the Case has a Judgment Date.")
                };
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            return _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(tract, user)).Result;
        }

        protected override BankruptcyPropertyAccountAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Setup(tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            public Request(string tractId)
            {
                TractId = tractId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; }
        }
    }
}