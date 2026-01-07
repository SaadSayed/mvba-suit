using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetSaleTemplateFileName : RequestHandler<GetSaleTemplateFileName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleTemplateFileName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get(IHaveCreatedBy templateData, DocumentType documentType, Sale sale)
        {
            var userDirectoryPath = GetUserDirectoryPath(templateData);

            var fileName = $"{sale.County.Name} {sale.SaleDate.DisplayAs_9_23_1976().Replace('/', '_')} {documentType.FileNameSuffix} - {_mediator.CurrentDateTime():yyyyMMdd.HHmmss}.docx";
            var sanitizedFileName = string.Join("", fileName.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(userDirectoryPath, sanitizedFileName);
        }

        private string GetUserDirectoryPath(IHaveCreatedBy templateData)
        {
            return _mediator.Send(new GetUserLegalDocumentsDirectory.Request(templateData.CreatedBy?.LoginName)).Result;
        }

        protected override string Handle(Request request)
        {
            return Get(request.TemplateData, request.DocumentType, request.Sale);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IHaveCreatedBy templateData, DocumentType documentType, Sale sale)
            {
                TemplateData = templateData;
                DocumentType = documentType;
                Sale = sale;
            }

            public IHaveCreatedBy TemplateData { get; }
            public DocumentType DocumentType { get; }
            public Sale Sale { get; }
        }
    }
}