using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenDomainEntityComment : RequestHandler<PopulateRavenDomainEntityComment.Request, Alert>
    {
        private static Alert Populate(IHavePopulateDomainEntityCommentFields source, RavenDomainEntityComment destination)
        {
            if (!source.IsValidRavenObject<RavenDomainEntityComment>(out var alert))
            {
                return alert;
            }

            destination.Text = source.Text;
            destination.Type = source.Type;
            destination.Version = source.Version;

            return Alert.Empty();
        }

        
        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateDomainEntityCommentFields source, RavenDomainEntityComment comment)
            {
                Source = source;
                Comment = comment;
            }

            public IHavePopulateDomainEntityCommentFields Source { get; }
            public RavenDomainEntityComment Comment { get; }
        }
    }
}