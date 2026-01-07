using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCanChangeSuitType : RequestHandler<GetCanChangeSuitType.Request, bool>
    {
        private static bool CanChangeSuitType(Case @case)
        {
            return !@case.FileDate.HasValue;
        }

        protected override bool Handle(Request request)
        {
            return CanChangeSuitType(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}