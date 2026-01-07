using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteAnswerByIdAngular : RequestHandler<DeleteAnswerByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAnswerByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(Answer answer)
        {
            var @case = answer.Case;

            var notification = _saveService.Delete<Answer>(answer.Id);
            @case.Answers.Remove(answer);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }
            var alert = notification.BuildAlert<Answer>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var answer = _mediator.GetAnswer(request.AnswerId); // checked
            return Delete(answer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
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