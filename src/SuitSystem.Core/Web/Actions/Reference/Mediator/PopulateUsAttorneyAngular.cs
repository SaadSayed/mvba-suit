using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateUsAttorneyAngular : RequestHandler<PopulateUsAttorneyAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateUsAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateUSAttorneyFieldsAngular source, USAttorney usAttorney)
        {
            if (!source.IsValid<USAttorney>(out var alert))
            {
                return alert;
            }

            usAttorney.Address = _mediator.Send(new ConvertToAddressWithCounty.Request(source.Address)).Result;
            // ReSharper disable once PossibleNullReferenceException
            // ReSharper disable once AssignNullToNotNullAttribute
            usAttorney.District = source.CourtDistrict.SelectedValue.Key;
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
            public Request(IHavePopulateUSAttorneyFieldsAngular source, USAttorney usAttorney)
            {
                Source = source;
                UsAttorney = usAttorney;
            }

            public IHavePopulateUSAttorneyFieldsAngular Source { get; }
            public USAttorney UsAttorney { get; }
        }
    }
}