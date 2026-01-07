using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{

    [UsedImplicitly]
    public sealed class GetAnswerAngular : RequestHandler<GetAnswerAngular.Request, AnswerModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAnswerAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AnswerModel Get(Answer answer)
        {
            _mediator.EnqueueRequestToUpdateServiceContactInfo(answer.Case);
            var model = _mediator.Send(new ConvertToAnswerModel.Request(answer)).Result;
            return model;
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
            var answer = _mediator.GetAnswer(request.AnswerId); // checked

            return Get(answer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AnswerModel>
        {
            public Request([NotNull] string answerId)
            {
                AnswerId = answerId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Answer))]
            public string AnswerId { get; }
        }
    }
}