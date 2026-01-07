using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDefendants : RequestHandler<GetDefendants.Request, IEnumerable<Defendant>>
    {
        private static IEnumerable<Defendant> Get(IEnumerable<Case> cases)
        {
            return cases.SelectMany(y => y.ActiveDefendants
                .Where(defendant => (!defendant.GetMailingAddress().IsNullOrEmpty() || defendant.DefendantType.IsGovernmentDefendant())
                                    && defendant.ServiceType != ServiceType.CitationByPosting
                                    && defendant.ServiceType != ServiceType.CitationByPublication));
        }

        protected override IEnumerable<Defendant> Handle(Request request)
        {
            return Get(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Defendant>>
        {
            public Request(IEnumerable<Case> cases)
            {
                Cases = cases;
            }

            public IEnumerable<Case> Cases { get; }
        }
    }

    [UsedImplicitly]
    public sealed class GetDefendantsWithAttorneys : RequestHandler<GetDefendantsWithAttorneys.Request, IEnumerable<Defendant>>
    {
        private static IEnumerable<Defendant> Get(IEnumerable<Case> cases) => cases.SelectMany(y => y.ActiveDefendants
            .Where(defendant =>
            {
                var hasValidDefendant = (!defendant.GetMailingAddress().IsNullOrEmpty() || defendant.DefendantType.IsGovernmentDefendant())
                                        && defendant.ServiceType != ServiceType.CitationByPosting
                                        && defendant.ServiceType != ServiceType.CitationByPublication;
                if (hasValidDefendant)
                {
                    return true;
                }
                var answer = defendant.Answers.OrderByDescending(x => x.AnswerDate ?? x.AdLitemAppointmentDate).FirstOrDefault();
                var hasAttorney = false;
                if (!(answer is null))
                {
                    hasAttorney = !(answer.Attorney is null) && !string.IsNullOrEmpty(answer.Attorney.Name);
                }

                return hasAttorney;
            }));

        protected override IEnumerable<Defendant> Handle(Request request)
        {
            return Get(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<Defendant>>
        {
            public Request(IEnumerable<Case> cases)
            {
                Cases = cases;
            }

            public IEnumerable<Case> Cases { get; }
        }
    }
}