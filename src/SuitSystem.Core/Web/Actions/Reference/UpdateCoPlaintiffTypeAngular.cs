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
    public sealed class UpdateCoPlaintiffTypeAngular : RequestHandler<UpdateCoPlaintiffTypeAngular.Request, AngularResponseModel<CoPlaintiffTypeAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCoPlaintiffTypeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<CoPlaintiffTypeAngularModel> Update(CoPlaintiffType coPlaintiffType, IHavePopulateCoPlaintiffTypeFields request)
        {
            var populateAlert = _mediator.Send(new PopulateCoPlaintiffType.Request(request, coPlaintiffType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<CoPlaintiffTypeAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(coPlaintiffType);
            var alert = notification.BuildAlert<CoPlaintiffType>(Operation.Save);
            var model = _mediator.Send(new ConvertToCoPlaintiffTypeAngularModel.Request(coPlaintiffType)).Result;
            return new AngularResponseModel<CoPlaintiffTypeAngularModel>(model, alert);
        }

        protected override AngularResponseModel<CoPlaintiffTypeAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<CoPlaintiffTypeAngularModel>(null, alert);
            }

            var coPlaintiffType = _mediator.GetCoPlaintiffType(request.Id); // checked

            return Update(coPlaintiffType, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<CoPlaintiffTypeAngularModel>>, IHavePopulateCoPlaintiffTypeFields
        {
            [TsNotNull, NotNull, ValidationType(typeof(CoPlaintiffType))]
            public string Id { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}