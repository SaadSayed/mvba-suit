using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class GetSuitCaseCourtCosts : RequestHandler<GetSuitCaseCourtCosts.Request, CaseFee>
    {
        private static CaseFee Exec(Case @case)
        {
            return @case.CaseFees.FirstOrDefault(caseFee => caseFee.Type == SuitCaseFeeType.CourtCosts);
        }

        protected override CaseFee Handle(Request request)
        {
            return Exec(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<CaseFee>
		{
			public Request([NotNull] Case @case)
			{
				Case = @case;
			}

			public Case Case { get; }
		}
	}
}