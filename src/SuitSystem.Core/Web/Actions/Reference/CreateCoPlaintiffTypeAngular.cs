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
    public sealed class CreateCoPlaintiffTypeAngular : RequestHandler<CreateCoPlaintiffTypeAngular.Request, AngularResponseModel<CoPlaintiffTypeAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCoPlaintiffTypeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<CoPlaintiffTypeAngularModel> Save(IHavePopulateCoPlaintiffTypeFields request)
        {
            var coPlaintiffType = _mediator.Send(new GetCoPlaintiffTypeByName.Request(request.Name)).Result ?? new CoPlaintiffType();
            var populateAlert = _mediator.Send(new PopulateCoPlaintiffType.Request(request, coPlaintiffType)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<CoPlaintiffTypeAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(coPlaintiffType);

            var model = _mediator.Send(new ConvertToCoPlaintiffTypeAngularModel.Request(coPlaintiffType)).Result;

            var alert = notification.BuildAlert<CoPlaintiffType>(Operation.Save);
            return new AngularResponseModel<CoPlaintiffTypeAngularModel>(model, alert);
        }

        protected override AngularResponseModel<CoPlaintiffTypeAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<CoPlaintiffTypeAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<CoPlaintiffTypeAngularModel>>, IHavePopulateCoPlaintiffTypeFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }

    public interface IHavePopulateCoPlaintiffTypeFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
    }
}