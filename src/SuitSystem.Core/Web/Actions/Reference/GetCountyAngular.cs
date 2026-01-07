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
    public sealed class GetCountyAngular : RequestHandler<GetCountyAngular.Request, CountyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CountyModel Edit(County county)
        {
            var countyModel = _mediator.Send(new ConvertToCountyModel.Request(county)).Result;
            countyModel.EFilingConfig = _mediator.Send(new GetCountyEFilingConfigurationModel.Request(county.Id)).Result;
            if (countyModel.EFilingConfig.Alert.IsError())
            {
                countyModel.Alert = countyModel.EFilingConfig.Alert;
            }

            return countyModel;
        }

        protected override CountyModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CountyModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked
            return Edit(county);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CountyModel>
        {
            public Request([NotNull] string countyId)
            {
                CountyId = countyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; }
        }
    }
}