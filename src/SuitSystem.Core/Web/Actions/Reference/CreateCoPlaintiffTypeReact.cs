using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateCoPlaintiffTypeReact : RequestHandler<CreateCoPlaintiffTypeReact.Request, ReactResponseModel<CoPlaintiffTypeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCoPlaintiffTypeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CoPlaintiffTypeReactModel> Save(IHavePopulateCoPlaintiffTypeFields request)
        {
            var coPlaintiffType = _mediator.Send(new GetCoPlaintiffTypeByName.Request(request.Name)).Result ?? new CoPlaintiffType();
            var populateAlert = _mediator.Send(new PopulateCoPlaintiffType.Request(request, coPlaintiffType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CoPlaintiffTypeReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(coPlaintiffType);

            var model = _mediator.Send(new ConvertToCoPlaintiffTypeReactModel.Request(coPlaintiffType)).Result;

            var alert = notification.BuildAlert<CoPlaintiffType>(Operation.Save);
            return new ReactResponseModel<CoPlaintiffTypeReactModel>(model, alert);
        }

        protected override ReactResponseModel<CoPlaintiffTypeReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CoPlaintiffTypeReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CoPlaintiffTypeReactModel>>, IHavePopulateCoPlaintiffTypeFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}