using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetUSAttorneyAngular : RequestHandler<GetUSAttorneyAngular.Request, USAttorneyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUSAttorneyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private USAttorneyAngularModel Edit(USAttorney usAttorney)
        {
            var model = _mediator.Send(new ConvertToUsAttorneyAngularModel.Request(usAttorney)).Result;
            return model;
        }

        protected override USAttorneyAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new USAttorneyAngularModel
                {
                    Alert = alert
                };
            }

            var federalAttorney = _mediator.GetUsAttorney(request.USAttorneyId); // checked

            return Edit(federalAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<USAttorneyAngularModel>
        {
            public Request(string usAttorneyId)
            {
                USAttorneyId = usAttorneyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(USAttorney))]
            public string USAttorneyId { get; }
        }
    }
}