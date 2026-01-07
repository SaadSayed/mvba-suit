using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateReferenceFirmAngular : RequestHandler<UpdateReferenceFirmAngular.Request, AngularResponseModel<FirmModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateReferenceFirmAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<FirmModel> Save(IHavePopulateFirmFields request, RavenReferenceFirm firm)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return new AngularResponseModel<FirmModel>(null, Alert.Failure("Firm Name cannot be empty"));
            }

            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirm.Request(firm, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FirmModel>(null, populateAlert);
            }
            var notification = _mediator.Send(new SaveRavenReferenceFirm.Request(firm)).Result;
            var model = _mediator.Send(new ConvertToReferenceFirmEditModel.Request(firm)).Result;
            var alert = notification.ToAlert();
            return new AngularResponseModel<FirmModel>(model, alert);
        }

        protected override AngularResponseModel<FirmModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<FirmModel>(null, alert);
            }
            if (request.ControlNumber.IsNullOrEmpty(true))
            {
                return new AngularResponseModel<FirmModel>(null, Alert.GetIdInvalidForTypeAlert<RavenReferenceFirm>(request.ControlNumber));
            }

            var firm = _mediator.TryGetReferenceFirm(request.ControlNumber);
            return Save(request, firm);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<FirmModel>>, IHavePopulateFirmFields
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string ControlNumber { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }
}