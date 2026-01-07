using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCoPlaintiffTypeReact : RequestHandler<UpdateCoPlaintiffTypeReact.Request, ReactResponseModel<CoPlaintiffTypeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCoPlaintiffTypeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CoPlaintiffTypeReactModel> Update(CoPlaintiffType coPlaintiffType, IHavePopulateCoPlaintiffTypeFields request)
        {
            var populateAlert = _mediator.Send(new PopulateCoPlaintiffType.Request(request, coPlaintiffType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CoPlaintiffTypeReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(coPlaintiffType);
            var alert = notification.BuildAlert<CoPlaintiffType>(Operation.Save);
            var model = _mediator.Send(new ConvertToCoPlaintiffTypeReactModel.Request(coPlaintiffType)).Result;
            return new ReactResponseModel<CoPlaintiffTypeReactModel>(model, alert);
        }

        protected override ReactResponseModel<CoPlaintiffTypeReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CoPlaintiffTypeReactModel>(null, alert);
            }

            var coPlaintiffType = _mediator.GetCoPlaintiffType(request.Id); // checked

            return Update(coPlaintiffType, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CoPlaintiffTypeReactModel>>, IHavePopulateCoPlaintiffTypeFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(CoPlaintiffType))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}