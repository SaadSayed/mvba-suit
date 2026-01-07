using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenReferenceFirmAttorney : RequestHandler<PopulateRavenReferenceFirmAttorney.Request, Alert>
    {
        private static Alert Convert(RavenReferenceFirmAttorney attorney, IHavePopulateRavenReferenceFirmAttorneyFields source)
        {
            if (!source.IsValidRavenObject<RavenReferenceFirmAttorney>(out var alert))
            {
                return alert;
            }
            attorney.Inactive = source.Inactive;
            attorney.Name = source.Name;
            attorney.EmailAddress = source.EmailAddress;
            if (attorney.Locations is null)
            {
                attorney.Locations = new List<string>();
            }

            if (!attorney.Locations.Contains(source.SelectedFirmLocation))
            {
                attorney.Locations.Add(source.SelectedFirmLocation);
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Attorney, request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public RavenReferenceFirmAttorney Attorney { get; }
            public IHavePopulateRavenReferenceFirmAttorneyFields Source { get; }

            public Request(RavenReferenceFirmAttorney attorney, IHavePopulateRavenReferenceFirmAttorneyFields source)
            {
                Attorney = attorney;
                Source = source;
            }
        }
    }
}