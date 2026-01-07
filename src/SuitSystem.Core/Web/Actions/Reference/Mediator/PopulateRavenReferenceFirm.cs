using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenReferenceFirm : RequestHandler<PopulateRavenReferenceFirm.Request, Alert>
    {
        private static Alert Convert(RavenReferenceFirm firm, IHavePopulateFirmFields source)
        {
            if (!source.IsValidRavenObject<RavenReferenceFirm>(out var alert))
            {
                return alert;
            }

            firm.Name = source.Name;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Firm, request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public RavenReferenceFirm Firm { get; }
            public IHavePopulateFirmFields Source { get; }

            public Request(RavenReferenceFirm firm, IHavePopulateFirmFields source)
            {
                Firm = firm;
                Source = source;
            }
        }
    }
}