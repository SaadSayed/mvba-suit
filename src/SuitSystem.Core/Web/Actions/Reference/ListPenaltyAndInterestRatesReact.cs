using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListPenaltyAndInterestRatesReact : RequestHandler<ListPenaltyAndInterestRatesReact.Request, ReactResponseListModel<PenaltyAndInterestRateReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListPenaltyAndInterestRatesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<PenaltyAndInterestRateReactModel> Handle(Request request)
        {
            var penaltyAndInterestRates = _mediator.Send(new GetAllPenaltyAndInterestRates.Request()).Result.ToList();
            var models = penaltyAndInterestRates
                .OrderBy(x => x.Name)
                .ThenBy(x => x.EffectiveTaxYear)
                .Select(GetPenaltyAndInterestRateListItemModel)
                .ToList();
            return new ReactResponseListModel<PenaltyAndInterestRateReactModel>(models, Alert.Empty());
        }

        private PenaltyAndInterestRateReactModel GetPenaltyAndInterestRateListItemModel(PenaltyAndInterestRate penaltyAndInterestRate)
        {
            return _mediator.Send(new ConvertToPenaltyAndInterestRateReactModel.Request(penaltyAndInterestRate)).Result;
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<PenaltyAndInterestRateReactModel>>
        {
        }
    }
}