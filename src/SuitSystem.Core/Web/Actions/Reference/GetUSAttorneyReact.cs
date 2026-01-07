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
    public sealed class GetUSAttorneyReact : RequestHandler<GetUSAttorneyReact.Request, ReactResponseModel<USAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUSAttorneyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private USAttorneyReactModel Get(USAttorney usAttorney)
        {
            var model = _mediator.Send(new ConvertToUsAttorneyReactModel.Request(usAttorney)).Result;
            return model;
        }

        protected override ReactResponseModel<USAttorneyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<USAttorneyReactModel>
                {
                    Alert = alert
                };
            }

            var federalAttorney = _mediator.GetUsAttorney(request.USAttorneyId); // checked

            return new ReactResponseModel<USAttorneyReactModel>(Get(federalAttorney), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<USAttorneyReactModel>>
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