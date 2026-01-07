using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SetupAnswerAngular : RequestHandler<SetupAnswerAngular.Request, AnswerModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupAnswerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AnswerModel Get(string caseIdentifier)
        {
            var suitCase = _mediator.TryGetSuitCaseFromRavenDb(caseIdentifier);
            if (suitCase is null)
            {
                return new AnswerModel
                {
                    Alert = Alert.Failure("Could not find case " + caseIdentifier + " in RavenDB.")
                };
            }
            var answerModel = _mediator.Send(new GetBaseAnswerModel.Request(suitCase, AnswerType.GetDefault())).Result;
            return answerModel;
        }

        protected override AnswerModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AnswerModel
                {
                    Alert = alert
                };
            }
            return Get(request.CaseIdOrKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AnswerModel>
        {
            public Request(string caseIdOrKey)
            {
                CaseIdOrKey = caseIdOrKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Case), FieldValidationType.DomainTypeIdOrKey)]
            public string CaseIdOrKey { get; }
        }
    }
}