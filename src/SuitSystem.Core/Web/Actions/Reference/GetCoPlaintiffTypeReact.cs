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
    public sealed class GetCoPlaintiffTypeReact : RequestHandler<GetCoPlaintiffTypeReact.Request, ReactResponseModel<CoPlaintiffTypeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCoPlaintiffTypeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseModel<CoPlaintiffTypeReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CoPlaintiffTypeReactModel>
                {
                    Alert = alert
                };
            }

            var coPlaintiffType = _mediator.GetCoPlaintiffType(request.CoPlaintiffTypeId); // checked
            var model = _mediator.Send(new ConvertToCoPlaintiffTypeReactModel.Request(coPlaintiffType)).Result;

            return new ReactResponseModel<CoPlaintiffTypeReactModel>(model, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CoPlaintiffTypeReactModel>>
        {
            public Request([NotNull] string coPlaintiffTypeId)
            {
                CoPlaintiffTypeId = coPlaintiffTypeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CoPlaintiffType))]
            public string CoPlaintiffTypeId { get; }
        }
    }
}