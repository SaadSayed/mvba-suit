using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetConfigureStateCourtEFilingAngular : RequestHandler<GetConfigureStateCourtEFilingAngular.Request, ConfigureStateCourtEFilingModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetConfigureStateCourtEFilingAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ConfigureStateCourtEFilingModel Configure(County county, StateCourt stateCourt)
        {
            var stateCourtModel = _mediator.Send(new ConvertToConfigureStateCourtEFilingModel.Request(stateCourt, county)).Result;
            stateCourtModel.EFilingConfig = _mediator.Send(new GetStateCourtEFilingConfigurationModel.Request(stateCourt.Id, county.Id)).Result;
            if (stateCourtModel.EFilingConfig.Alert.IsError())
            {
                stateCourtModel.Alert = stateCourtModel.EFilingConfig.Alert;
            }

            return stateCourtModel;
        }

        protected override ConfigureStateCourtEFilingModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ConfigureStateCourtEFilingModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked
            var stateCourt = _mediator.GetStateCourt(request.ReferrerId); // checked
            if (stateCourt.Counties.All(x => x.Id != county.Id))
            {
                return new ConfigureStateCourtEFilingModel
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<County>(request.CountyId)
                };
            }
            return Configure(county, stateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ConfigureStateCourtEFilingModel>
        {
            public Request([NotNull] string countyId, [NotNull] string referrerId)
            {
                CountyId = countyId;
                ReferrerId = referrerId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; }
            [TsNotNull, NotNull, ValidationType(typeof(StateCourt))]
            public string ReferrerId { get; }
        }
    }
}