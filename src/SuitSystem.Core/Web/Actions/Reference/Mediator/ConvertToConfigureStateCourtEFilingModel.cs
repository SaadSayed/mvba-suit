using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToConfigureStateCourtEFilingModel : RequestHandler<ConvertToConfigureStateCourtEFilingModel.Request, ConfigureStateCourtEFilingModel>
    {
        private static ConfigureStateCourtEFilingModel Convert(StateCourt stateCourt, County county)
        {
            var stateCourtModel = new ConfigureStateCourtEFilingModel
            {
                Id = stateCourt.Id,
                CountyId = county.Id,
                CourtDescription = stateCourt.GetCourtDescription(),
                CountyName = county.Name
            };
            return stateCourtModel;
        }

        protected override ConfigureStateCourtEFilingModel Handle(Request request)
        {
            return Convert(request.StateCourt, request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ConfigureStateCourtEFilingModel>
        {
            public Request([NotNull] StateCourt stateCourt, [NotNull] County county)
            {
                StateCourt = stateCourt;
                County = county;
            }

            [NotNull]
            public StateCourt StateCourt { get; }
            [NotNull]
            public County County { get; }
        }
    }
}