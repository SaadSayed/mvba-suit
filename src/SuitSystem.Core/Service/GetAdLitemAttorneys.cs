using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetAdLitemAttorneys : RequestHandler<GetAdLitemAttorneys.Request, IList<NonMvbaAttorney>>
    {
        private static IList<NonMvbaAttorney> Get(Case @case)
        {
            if (@case?.Answers is null)
            {
                return new List<NonMvbaAttorney>();
            }

            var adLitemAttorneys = @case.Answers.Where(x => x.AnswerType == AnswerType.AdLitem)
                .OrderByDescending(x => x.AnswerDate)
                .Where(x => x.Attorney?.IsValid() == true)
                .Select(x => x.Attorney)
                .ToList();
            return adLitemAttorneys;
        }

        protected override IList<NonMvbaAttorney> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<NonMvbaAttorney>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}