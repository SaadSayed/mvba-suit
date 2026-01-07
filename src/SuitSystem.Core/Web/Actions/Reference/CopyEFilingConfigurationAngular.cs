using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CopyEFilingConfigurationAngular : RequestHandler<CopyEFilingConfigurationAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CopyEFilingConfigurationAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Copy(int countyId, int stateCourtId, EFileTexasFilingType eFileTexasFilingType, string requestFilingCode)
        {
            if (!string.IsNullOrEmpty(requestFilingCode))
            {
                if (eFileTexasFilingType is null)
                {
                    return Alert.GetIdInvalidForEnumAlert<EFileTexasFilingType>("","Filing type");
                }
            }

            var setting = _mediator.TryGetEFileTexasSettings() ?? new EFileTexasSettings();
            setting.CountyId = countyId;
            setting.StateCourtId = stateCourtId;
            setting.CountyConfiguration = eFileTexasFilingType == EFileTexasFilingType.Initial;
            var notification = _mediator.SaveToSqlServer(setting);
            var alert = notification.ToAlert("E-Filing configuration copied.");
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var county = _mediator.GetCounty(request.CountyId); // checked
            var stateCourtId = 0;
            if (request.StateCourtIds.Any())
            {
                foreach (var id in request.StateCourtIds)
                {
                    var stateCourt = _mediator.GetStateCourt(id); // checked
                    stateCourtId = stateCourt.Id;
                    break;
                }
            }
            var type = request.FilingType is null ? null : EFileTexasFilingType.GetFor(request.FilingType); // checked

            return Copy(county.Id, stateCourtId, type, request.FilingCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            [TsNull, CanBeNull]
            public string FilingCode { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(EFileTexasFilingType))]
            public string FilingType { get; set; }
            // ReSharper disable once CollectionNeverUpdated.Global
            [NotNull, TsNotNull, ValidationType(typeof(StateCourt))]
            public IList<int> StateCourtIds { get; set; } = new List<int>();
        }
    }
}