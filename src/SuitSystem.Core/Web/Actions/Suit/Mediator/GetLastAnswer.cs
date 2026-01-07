using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetLastAnswer : RequestHandler<GetLastAnswer.Request, string>
    {
        public static string Get(Defendant defendant)
        {
            var answer = defendant.Answers.OrderByDescending(x => x.AnswerDate??x.AdLitemAppointmentDate).FirstOrDefault();
            if (answer is null)
            {
                return "";
            }

            var answerDate = answer.AnswerDate.HasValue ? answer.AnswerDate.DisplayAs_9_23_1976() : "";
            var answerType = !(answer.AnswerType is null) ? answer.AnswerType.Description : "";
            return $"{answerDate} {answerType} {answer.Attorney?.Name}";
        }

        protected override string Handle(Request request)
        {
            return Get(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}