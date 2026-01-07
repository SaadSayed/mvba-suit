using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDocumentGenerationModel : RequestHandler<GetDocumentGenerationModel.Request, DocumentGenerationAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDocumentGenerationModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DocumentGenerationAngularModel Get(Request request)
        {
            var documentTypes = request.DocumentTypes;
            var documentSelectionType = request.EntityType;
            var id = documentSelectionType.GetIntId(_mediator, request.EntityId);
            if (!documentSelectionType.IsValidEntity(_mediator, id))
            {
                return new DocumentGenerationAngularModel
                {
                    Alert = Alert.Failure("'" + id + "' is not a valid id for a " + documentSelectionType.Description)
                };
            }

            var model2 = new DocumentGenerationAngularModel();
            model2.EntityId = request.EntityId;
            model2.EntityType = documentSelectionType.Key;
            model2.Details = id > 0 ? documentSelectionType.GetTitle(_mediator, id) : "";
            model2.DocumentTypesDisplay = documentTypes.Select(documentType => documentType.Description).ToList().CombineAsEnglishSentence();
            model2.DocumentTypes = documentTypes.Select(documentType => documentType.Key).ToList();
            model2.DocumentCategory = request.DocumentCategory;
            return model2;
        }

        protected override DocumentGenerationAngularModel Handle(Request request)
        {
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentGenerationAngularModel>
        {
            public Request([NotNull]DocumentSelectionType entityType, [NotNull] IList<DocumentType> documentTypes, [NotNull] string documentCategory, int entityId)
            {
                EntityType = entityType;
                DocumentTypes = documentTypes;
                DocumentCategory = documentCategory;
                EntityId = entityId.ToString();
            }
            public Request([NotNull]string entityType, [NotNull] IList<DocumentType> documentTypes, [NotNull] string documentCategory, string entityId)
            {
                EntityType = DocumentSelectionType.GetFor(entityType);
                DocumentTypes = documentTypes;
                DocumentCategory = documentCategory;
                EntityId = entityId;
            }

            public DocumentSelectionType EntityType { get; }
            public IList<DocumentType> DocumentTypes { get; }
            public string DocumentCategory { get; }

            public string EntityId { get; }
        }
    }
}