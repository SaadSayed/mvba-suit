using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetPenaltyAndInterestRatesDropDownList : RequestHandler<GetPenaltyAndInterestRatesDropDownList.Request, SemanticDropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetPenaltyAndInterestRatesDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(PenaltyAndInterestRate x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Name, x.Name);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var penaltyAndInterestRates = _mediator.Send(new GetAllPenaltyAndInterestRates.Request()).Result
                .GroupBy(x => x.Name).Select(x => x.First()) // names are overloaded, show each name once
                .ToDictionary(x => x.Name, x => x);

            return new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = penaltyAndInterestRates.Values
                    .OrderBy(x => x.Name)
                    .Select(GetItem)
                    .ToList()
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(PenaltyAndInterestRate selected = null)
            {
                Selected = selected;
            }

            public PenaltyAndInterestRate Selected { get; }
        }
    }
}