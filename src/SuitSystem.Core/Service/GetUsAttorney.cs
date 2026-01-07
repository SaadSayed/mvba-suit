using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetUsAttorney : RequestHandler<GetUsAttorney.Request, USAttorney>
    {
        private static USAttorney Get(Case @case)
        {
            var filingCounty = @case.FilingCounty;
            return filingCounty?.UsAttorney;
        }

        protected override USAttorney Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorney>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}