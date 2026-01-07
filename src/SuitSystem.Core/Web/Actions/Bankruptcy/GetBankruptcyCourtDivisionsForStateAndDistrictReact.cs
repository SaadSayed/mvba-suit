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
    public sealed class GetBankruptcyCourtDivisionsForStateAndDistrictReact : RequestHandler<GetBankruptcyCourtDivisionsForStateAndDistrictReact.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCourtDivisionsForStateAndDistrictReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel Get(Request request)
        {
            var state = State.GetFor(request.StateKey);

            var district = _mediator.Send(new ConvertNullBankruptcyCourtDropDownListValueToNull.Request(request.CourtDistrictKey)).Result;
            var courts = _mediator.GetAllBankruptcyCourts()
                .Where(x => x.State == state)
                .Where(x => x.District == district)
                .WhereActiveOrInUse(null)
                .ToList();
            var values = courts
                .Select(x => _mediator.Send(new ConvertNullBankruptcyCourtToDropDownListValue.Request(x.Division)).Result)
                .Distinct()
                .OrderBy(x => x)
                .Select(x => new KeyValue(x, x))
                .ToList();
            return new ListModel(values, Alert.Empty());
        }

        protected override ListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ListModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(State))]
            public string StateKey { get; set; } = "";
            [TsNull, CanBeNull]
            public string CourtDistrictKey { get; set; }
        }
    }
}