using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteEFileTexasFilingEnvelopeNonLeadDocumentAngular : RequestHandler<DeleteEFileTexasFilingEnvelopeNonLeadDocumentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteEFileTexasFilingEnvelopeNonLeadDocumentAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(ModelWithIntId model)
        {
            var eFileTexasDocument = _mediator.TryGetEFileTexasDocument(model.Id);
            if (eFileTexasDocument is null)
            {
                return Alert.Success("Deleted."); // apparently
            }
            var documentType = eFileTexasDocument.EFileTexasDocumentType.Description;
            var notification = _saveService.Delete<EFileTexasDocument>(eFileTexasDocument.Id);
            return notification.ToAlert($"{documentType} was successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            return Delete(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ModelWithIntId model)
            {
                Model = model;
            }

            public ModelWithIntId Model { get; }
        }
    }
}