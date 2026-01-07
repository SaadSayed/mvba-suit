using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UploadLeadDocumentAngular : RequestHandler<UploadLeadDocumentAngular.Request, SavedModelWithStringId>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UploadLeadDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SavedModelWithStringId SaveFiling(string formKey, IHaveCreateLeadDocumentInfo model, IHttpPostedFileBaseWrapper requestHttpPostedFileBaseWrapper)
        {
            _mediator.Send(new RemoveEntryFromSession.Request(formKey));
            return _mediator.Send(new SaveLeadDocumentFiling.Request(model, requestHttpPostedFileBaseWrapper)).Result;
        }

        protected override SavedModelWithStringId Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new SavedModelWithStringId
                {
                    Alert = alert
                };
            }

            var model = _mediator.TryGetEntryFromSession<IHaveCreateLeadDocumentInfo>(request.FormKey);
            if (model is null)
            {
                return new SavedModelWithStringId
                {
                    Alert = Alert.Failure("Could not find file info in session")
                };
            }

            return SaveFiling(request.FormKey, model, request.HttpPostedFileBaseWrapper);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SavedModelWithStringId>
        {
            public Request(string formKey, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
            {
                FormKey = formKey;
                HttpPostedFileBaseWrapper = httpPostedFileBaseWrapper;
            }

            [TsNotNull, NotNull]
            public string FormKey { get; }
            [TsNotNull, NotNull]
            public IHttpPostedFileBaseWrapper HttpPostedFileBaseWrapper { get; }
        }
    }
}