using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeletePartyConfigurationsAngular : RequestHandler<DeletePartyConfigurationsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeletePartyConfigurationsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(Request request, int countyId, int? stateCourtId, List<int> stateCourtIds, EFileTexasFilingType filingType)
        {
            Alert alert;
            if (filingType == EFileTexasFilingType.Initial)
            {
                alert = _mediator.Send(new DeleteCountyEFilingPartyConfigurations.Request(countyId)).Result;
            }
            else
            {
                alert = _mediator.Send(new DeleteStateCourtEFilingPartyConfigurations.Request(countyId, stateCourtId, filingType.Key, stateCourtIds)).Result;
            }

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var county = _mediator.GetCounty(request.CountyId); // checked
            int? stateCourtId = null;
            if (!(request.StateCourtId is null))
            {
                var stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
                stateCourtId = stateCourt.Id;
            }
            var stateCourtIds = new List<int>();
            foreach (var id in request.StateCourtIds)
            {
                var stateCourt = _mediator.GetStateCourt(id); // checked
                stateCourtIds.Add(stateCourt.Id);
            }

            var filingType = EFileTexasFilingType.GetFor(request.FilingType);
            return Delete(request, county.Id, stateCourtId, stateCourtIds, filingType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingType { get; set; } = "";
            // ReSharper disable once CollectionNeverUpdated.Global
            [TsNotNull, NotNull, ValidationType(typeof(StateCourt)), ValidationFieldLabel("State Court")]
            public IList<string> StateCourtIds { get; set; } = new List<string>();
        }
    }
}