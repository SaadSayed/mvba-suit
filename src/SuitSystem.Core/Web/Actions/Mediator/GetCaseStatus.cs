using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseStatus : RequestHandler<GetCaseStatus.Request, string>
    {
        private static string Get(RavenSuitCase suitCase)
        {
            if (suitCase.CaseStatus is null)
            {
                return "";
            }

            return suitCase.CaseStatus == SuitCaseStatusType.Judgment.Key || suitCase.CaseStatus == SuitCaseStatusType.Sale.Key || suitCase.CaseStatus == SuitCaseStatusType.Released.Key
                ? $"{SuitCaseStatusType.GetFor(suitCase.CaseStatus).Label} ({JudgmentType.GetFor(suitCase.JudgmentType).DisplayDescription})"
                : SuitCaseStatusType.GetFor(suitCase.CaseStatus).Label;
        }

        protected override string Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(RavenSuitCase @case)
            {
                Case = @case;
            }

            public RavenSuitCase Case { get; }
        }
    }
}