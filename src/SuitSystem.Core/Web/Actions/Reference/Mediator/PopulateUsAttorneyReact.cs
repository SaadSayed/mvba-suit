using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateUsAttorneyReact : RequestHandler<PopulateUsAttorneyReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateUsAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateUSAttorneyFieldsReact source, USAttorney usAttorney)
        {
            if (!source.IsValid<USAttorney>(out var alert))
            {
                return alert;
            }

            usAttorney.Address = _mediator.Send(new ConvertToAddressWithCounty.Request(source.Address)).Result;
            if (!usAttorney.Address.IsValid())
            {
                return Alert.Failure("A valid address is required.");
            }

            var courts = _mediator.GetAllBankruptcyCourts();
            var matchingDistricts = courts.Where(x => x.District == source.CourtDistrict).ToList();
            if (!matchingDistricts.Any())
            {
                return Alert.Failure("There is no Bankruptcy Court with district '" + source.CourtDistrict + "'.");
            }

            usAttorney.District = source.CourtDistrict;
            var matchingDivisions = matchingDistricts.Where(x => x.Division == source.CourtDivision).ToList();
            if (!matchingDivisions.Any())
            {
                return Alert.Failure("There is no Bankruptcy Court with district '" + source.CourtDistrict + "' and division '"+source.CourtDivision+"'.");
            }

            usAttorney.Division = source.CourtDivision;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.UsAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateUSAttorneyFieldsReact source, USAttorney usAttorney)
            {
                Source = source;
                UsAttorney = usAttorney;
            }

            public IHavePopulateUSAttorneyFieldsReact Source { get; }
            public USAttorney UsAttorney { get; }
        }
    }
}