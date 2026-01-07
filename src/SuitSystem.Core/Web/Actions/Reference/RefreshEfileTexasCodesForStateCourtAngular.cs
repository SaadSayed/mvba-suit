using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class RefreshEfileTexasCodesForStateCourtAngular : RequestHandler<RefreshEfileTexasCodesForStateCourtAngular.Request, Alert>
    {
        private readonly IEFileTexasCachedInfoCommon _cache;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RefreshEfileTexasCodesForStateCourtAngular(
            IMediator mediator,
            IEFileTexasCachedInfoCommon cache)
        {
            _mediator = mediator;
            _cache = cache;
        }

        private Alert Refresh(List<County> counties, StateCourt stateCourt)
        {
            foreach (var county in counties)
            {
                var courtCode = stateCourt.EFileTexasCourt(county)?.Code;
                if (courtCode is null)
                {
                    continue;
                }

                var policyFileName = GetCourtPolicy.GetPolicyFileName(courtCode);
                var sanitizedCourtCode = RefreshEfileTexasCodesForCountyAngular.GetSanitizedCourtCode(courtCode) + ".";
                var keys = _cache.CacheService.Keys.Where(x => x.Equals(policyFileName) || x.StartsWith(sanitizedCourtCode)).ToList();
                foreach (var key in keys)
                {
                    _cache.CacheService.Remove(key);
                }

                _mediator.Send(new EnsureCodesAreCachedForCourt.Request(courtCode, county)).Wait();
            }

            return Alert.Success("Codes refreshed.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var stateCourt = _mediator.GetStateCourt(request.Id); // checked
            var countyIds = request.County.SelectedValues.Select(x => x.Id).ToList();
            var counties = countyIds.Select(x => _mediator.GetCounty(x)).ToList(); // checked
            return Refresh(counties, stateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public MultiSelectRequestModelHavingSelectedValuesWithId County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNotNull, NotNull, ValidationType(typeof(StateCourt))]
            public string Id { get; set; } = "";
        }
    }
}