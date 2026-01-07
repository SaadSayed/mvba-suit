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
    public sealed class GetOfficeReact : RequestHandler<GetOfficeReact.Request, ReactResponseModel<OfficeReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetOfficeReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private OfficeReactModel Get(Office office)
        {
            var officeModel = _mediator.Send(new ConvertToOfficeReactModel.Request(office)).Result;

            return officeModel;
        }

        protected override ReactResponseModel<OfficeReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<OfficeReactModel>
                {
                    Alert = alert
                };
            }

            var office = _mediator.GetOffice(request.OfficeId); // checked

            return new ReactResponseModel<OfficeReactModel>(Get(office), Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<OfficeReactModel>>
        {
            public Request([NotNull] string officeId)
            {
                OfficeId = officeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Office), FieldValidationType.DomainTypeId)]
            public string OfficeId { get; }
        }
    }
}