using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetDefendantAttorneys : RequestHandler<GetDefendantAttorneys.Request, List<NonMvbaAttorney>>
    {
        public static List<NonMvbaAttorney> Get(Case @case)
        {
            var attorneys = @case.ActiveDefendants
                .Select(defendant => defendant.Answers.OrderByDescending(x => x.AnswerDate ?? x.AdLitemAppointmentDate).FirstOrDefault().ToNonNull())
                .Where(answer => answer.Attorney?.IsValid() == true && answer.AnswerType != AnswerType.AdLitem && answer.AnswerType != AnswerType.Disclaimer)
                .Select(answer => answer.Attorney);
            return attorneys.Distinct().ToList();
        }

        protected override List<NonMvbaAttorney> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<NonMvbaAttorney>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}