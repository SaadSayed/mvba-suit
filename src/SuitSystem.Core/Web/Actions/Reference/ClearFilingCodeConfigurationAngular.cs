using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ClearFilingCodeConfigurationAngular : RequestHandler<ClearFilingCodeConfigurationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearFilingCodeConfigurationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Clear(Request request)
        {
            var county = _mediator.GetCounty(request.CountyId); // checked
            Alert alert;
            if (request.FilingType == EFileTexasFilingType.Initial.Key)
            {
                alert = _mediator.Send(new SaveCountyEFilingFilingCodeConfiguration.Request(county.Id, request.EFileTexasConfigurationType, request.FilingCodeConfiguration, request.FilingType)).Result;
            }
            else
            {
                int? stateCourtId = null;
                if (!(request.StateCourtId is null))
                {
                    var stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
                    stateCourtId = stateCourt.Id;
                }

                var stateCourtIds = new List<int>();
                if (!(request.StateCourtIds is null))
                {
                    foreach (var id in request.StateCourtIds)
                    {
                        var stateCourt = _mediator.GetStateCourt(id); // checked
                        stateCourtIds.Add(stateCourt.Id);
                    }
                }
                alert = _mediator.Send(new ClearStateCourtEFilingFilingCodeConfiguration.Request(county.Id, stateCourtId, request.EFileTexasConfigurationType, request.FilingType, stateCourtIds, request.FilingCodeConfiguration)).Result.ToAlert();
            }

            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Clear(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasConfigurationType))]
            public string EFileTexasConfigurationType { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingType { get; set; }
            // ReSharper disable once CollectionNeverUpdated.Global
            [TsNull, CanBeNull, ValidationType(typeof(StateCourt)), ValidationFieldLabel("State Court")]
            public IList<string> StateCourtIds { get; set; }
            [TsNotNull, NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public CodeWithTypeModel FilingCodeConfiguration { get; set; } = null;
        }
    }
}