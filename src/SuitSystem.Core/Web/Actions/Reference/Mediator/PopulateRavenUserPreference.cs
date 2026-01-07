using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenUserPreference : RequestHandler<PopulateRavenUserPreference.Request, Alert>
    {
        private static Alert Populate(IHavePopulateUserPreferenceFields source, RavenUserPreference destination)
        {
            if (!source.IsValidRavenObject<RavenUserPreference>(out var alert))
            {
                return alert;
            }

            destination.SettingIds = source.SettingIds;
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
            public Request(IHavePopulateUserPreferenceFields source, RavenUserPreference comment)
            {
                Source = source;
                Comment = comment;
            }

            public IHavePopulateUserPreferenceFields Source { get; }
            public RavenUserPreference Comment { get; }
        }
    }
}