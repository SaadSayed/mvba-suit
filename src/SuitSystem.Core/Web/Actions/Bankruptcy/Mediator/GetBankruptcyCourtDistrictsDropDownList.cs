using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCourtDistrictsDropDownList : RequestHandler<GetBankruptcyCourtDistrictsDropDownList.Request, SemanticDropDownListModel>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string NullDropDownListValue = "-NONE-";

        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetBankruptcyCourtDistrictsDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(BankruptcyCourt x)
        {
            if (x is null)
            {
                return new DropDownListItemModel(NullDropDownListValue, NullDropDownListValue);
            }

            return new DropDownListItemModel(x.District ?? NullDropDownListValue, x.District ?? NullDropDownListValue);
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Court),
                Values = _mediator.GetAllBankruptcyCourts()
                    .Where(x => request.State is null || x.State == request.State)
                    .WhereActiveOrInUse(request.Court)
                    .GroupBy(x => x.District)
                    .Select(x => x.First())
                    .OrderBy(x => x.District)
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(State state = null, BankruptcyCourt court = null)
            {
                State = state ?? court?.State;
                Court = court;
            }

            public BankruptcyCourt Court { get; }
            public State State { get; }
        }
    }
}