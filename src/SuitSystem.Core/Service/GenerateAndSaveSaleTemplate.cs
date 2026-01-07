using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GenerateAndSaveSaleTemplate : RequestHandler<GenerateAndSaveSaleTemplate.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAndSaveSaleTemplate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private Notification Generate(TemplateData templateData, DocumentType documentType, Sale sale, IXpertdocTemplateData templateDataData)
        {
            var filePath = _mediator.Send(new GetSaleTemplateFileName.Request(templateData, documentType, sale)).Result;
            return QueueTemplateGeneration(templateDataData, documentType, filePath, templateData.CreatedBy);
        }

        private Notification QueueTemplateGeneration(IXpertdocTemplateData templateData, DocumentType documentType, string documentFilePath, User user)
        {
            var templateClassName = documentType.TemplateClassName;
            return _mediator.Send(new QueueTemplateGeneration.Request(templateData, templateClassName, documentType.Description, documentFilePath, user)).Result;
        }

        protected override Notification Handle(Request request)
        {
            return Generate(request.TemplateData, request.DocumentType, request.Sale, request.TemplateDataData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(TemplateData templateData, DocumentType documentType, Sale sale, IXpertdocTemplateData templateDataData)
            {
                TemplateData = templateData;
                DocumentType = documentType;
                Sale = sale;
                TemplateDataData = templateDataData;
            }

            public TemplateData TemplateData { get; }
            public DocumentType DocumentType { get; }
            public Sale Sale { get; }
            public IXpertdocTemplateData TemplateDataData { get; }
        }
    }
}