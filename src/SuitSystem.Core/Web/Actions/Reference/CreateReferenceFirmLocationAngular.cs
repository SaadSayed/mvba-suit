using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateReferenceFirmLocationAngular : RequestHandler<CreateReferenceFirmLocationAngular.Request, SavedModelWithStringId>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [DebuggerStepThrough]
        public CreateReferenceFirmLocationAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private SavedModelWithStringId Save(IHavePopulateReferenceFirmLocationFields request)
        {
            var referenceFirmLocation = new RavenReferenceFirmLocation
            {
                ReferenceFirmControlNumber = request.ReferenceFirmControlNumber,
                ControlNumber = GetNewControlNumber(request.ReferenceFirmControlNumber),
                Inactive = false
            };

            var populateAlert = _mediator.Send(new PopulateRavenReferenceFirmLocation.Request(request, referenceFirmLocation)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new SavedModelWithStringId(null, populateAlert);
            }

            var notification = _mediator.Send(new SaveRavenReferenceFirmLocation.Request(referenceFirmLocation)).Result;
            return new SavedModelWithStringId(referenceFirmLocation.ControlNumber, notification.ToAlert());
        }

        private string GetNewControlNumber(string referenceFirmControlNumber)
        {
            string controlNumber;
            do
            {
                controlNumber = Actions.Mediator.GetNewControlNumber.CreateRandomControlNumber();
            } while (ControlNumberIsInUse(new RavenControlNumber(referenceFirmControlNumber, controlNumber)));

            return new RavenControlNumber(referenceFirmControlNumber, controlNumber).ToString();
        }

        private bool ControlNumberIsInUse(RavenControlNumber ravenControlNumber)
        {
            var isInUse = !(_ravenDbRepository.Get<RavenReferenceFirmLocation>(ravenControlNumber) is null);
            return isInUse;
        }

        protected override SavedModelWithStringId Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SavedModelWithStringId(null, alert);
            }
            return Save(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SavedModelWithStringId>, IHavePopulateReferenceFirmLocationFields
        {
            [TsNotNull]
            public RequestUsAddressModel Address { get; set; } = new RequestUsAddressModel();
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public RequestPhoneModel Fax { get; set; }
            public bool Inactive { get; set; }
            [TsNotNull]
            public string LocationName { get; set; } = "";
            [TsNotNull]
            public string ReferenceFirmControlNumber { get; set; } = "";
        }
    }
}