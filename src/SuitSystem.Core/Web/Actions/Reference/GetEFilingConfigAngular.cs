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
    public sealed class GetEFilingConfigAngular : RequestHandler<GetEFilingConfigAngular.Request, EFilingConfigurationModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFilingConfigAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EFilingConfigurationModel Edit(int countyId)
        {
            return _mediator.Send(new GetCountyEFilingConfigurationModel.Request(countyId)).Result;
        }

        protected override EFilingConfigurationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EFilingConfigurationModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked
            return Edit(county.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFilingConfigurationModel>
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