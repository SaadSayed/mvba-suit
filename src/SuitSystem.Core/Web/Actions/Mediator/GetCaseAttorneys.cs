using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseAttorneys : RequestHandler<GetCaseAttorneys.Request, IEnumerable<CaseAttorney>>
    {
        [NotNull]
        public static IEnumerable<CaseAttorney> Get(IEnumerable<Case> cases)
        {
            var caseAttorneys = new List<CaseAttorney>();
            foreach (var @case in cases)
            {
                var attorneys = @case.ActiveDefendants.Where(x => x.Answers.Any())
                    .Select(x => x.Answers.OrderByDescending(answer => answer.AnswerDate ?? answer.AdLitemAppointmentDate).First())
                    .Where(x => !(x.Attorney is null) && (!string.IsNullOrEmpty(x.Attorney.BarNumber) || !string.IsNullOrEmpty(x.Attorney.Name)))
                    .Select(GetCaseAttorney)
                    .Distinct(new CaseAttorneyComparer());
                caseAttorneys.AddRange(attorneys);
            }

            return caseAttorneys;
        }

        private static CaseAttorney GetCaseAttorney(Answer answer)
        {
            return new CaseAttorney
            {
                Case = answer.Case,
                Attorney = answer.Attorney,
                Defendants = answer.Defendants.ToList()
            };
        }

        protected override IEnumerable<CaseAttorney> Handle(Request request)
        {
            return Get(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<CaseAttorney>>
        {
            public Request(IEnumerable<Case> cases)
            {
                Cases = cases;
            }

            public IEnumerable<Case> Cases { get; }
        }
    }
}