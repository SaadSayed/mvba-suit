using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetCourtDivisionsForStateAndDistrictAngular : RequestHandler<GetCourtDivisionsForStateAndDistrictAngular.Request, DivisionsForCourt>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtDivisionsForStateAndDistrictAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DivisionsForCourt Get(Request request)
        {
            var state = State.GetFor(request.SelectedStateKey);

            var district = _mediator.Send(new ConvertNullBankruptcyCourtDropDownListValueToNull.Request(request.SelectedCourtDistrictKey)).Result;
            var courts = _mediator.GetAllBankruptcyCourts()
                .Where(x => x.State == state)
                .Where(x => x.District == district)
                .WhereActiveOrInUse(null)
                .ToList();
            return new DivisionsForCourt
            {
                CourtDivision = new DropDownListModel
                {
                    Values = courts
                        .Select(x => _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(x.Division)).Result)
                        .Distinct()
                        .OrderBy(x => x)
                        .Select(x => new KeyValue(x, x))
                        .ToList(),
                    Alert = Alert.Empty()
                }
            };
        }

        protected override DivisionsForCourt Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DivisionsForCourt
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DivisionsForCourt>
        {
            [TsNotNull, NotNull, ValidationType(typeof(State))]
            public string SelectedStateKey { get; set; } = "";
            [TsNull, CanBeNull]
            public string SelectedCourtDistrictKey { get; set; }
        }
    }
}