using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListPenaltyAndInterestRatesAngular : RequestHandler<ListPenaltyAndInterestRatesAngular.Request, ListModel<PenaltyAndInterestRateListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListPenaltyAndInterestRatesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<PenaltyAndInterestRateListItemModel> Handle(Request request)
        {
            var penaltyAndInterestRates = _mediator.Send(new GetAllPenaltyAndInterestRates.Request()).Result.ToList();
            var users = penaltyAndInterestRates
                .OrderBy(x => x.Name)
                .ThenBy(x => x.EffectiveTaxYear)
                .Select(GetPenaltyAndInterestRateListItemModel)
                .ToList();
            return new ListModel<PenaltyAndInterestRateListItemModel>(users);
        }

        private static PenaltyAndInterestRateListItemModel GetPenaltyAndInterestRateListItemModel(PenaltyAndInterestRate x)
        {
            return new PenaltyAndInterestRateListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name + " (" + x.EffectiveTaxYear + ")"
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<PenaltyAndInterestRateListItemModel>>
        {
        }
    }
}