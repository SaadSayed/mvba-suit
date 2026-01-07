using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class CreateReferenceFirmAngular : RequestHandler<CreateReferenceFirmAngular.Request, AngularResponseModel<FirmModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _repository;

        [DebuggerStepThrough]
        public CreateReferenceFirmAngular(
            IMediator mediator,
            IRavenDbRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private AngularResponseModel<FirmModel> Save(IHavePopulateFirmFields request)
        {
            if (string.IsNullOrEmpty(request.Name))
            {
                return new AngularResponseModel<FirmModel>
                {
                    Alert = Alert.Failure("Firm Name cannot be empty.")
                };
            }

            var firm = new RavenReferenceFirm
            {
                ControlNumber = GetNewControlNumber(),
                Inactive = false
            };

            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirm.Request(firm, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<FirmModel>(null, populateAlert);
            }
            var notification = _mediator.Send(new SaveRavenReferenceFirm.Request(firm)).Result;
            var model = _mediator.Send(new ConvertToReferenceFirmEditModel.Request(firm)).Result;
            return new AngularResponseModel<FirmModel>(model, notification.ToAlert());
        }

        private string GetNewControlNumber()
        {
            string controlNumber;
            do
            {
                controlNumber = Actions.Mediator.GetNewControlNumber.CreateRandomControlNumber();
            } while (ControlNumberIsInUse(controlNumber));

            return controlNumber;
        }

        private bool ControlNumberIsInUse(string controlNumber)
        {
            var ravenControlNumber = new RavenControlNumber(controlNumber);
            var isInUse = !(_repository.Get<RavenReferenceFirm>(ravenControlNumber) is null);
            return isInUse;
        }

        protected override AngularResponseModel<FirmModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<FirmModel>(null, alert);
            }
            return Save(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<FirmModel>>, IHavePopulateFirmFields
        {
            [TsNotNull]
            public string Name { get; set; } = "";
        }
    }

    public interface IHavePopulateFirmFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
    }
}