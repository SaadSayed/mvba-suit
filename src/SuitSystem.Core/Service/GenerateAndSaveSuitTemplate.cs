using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GenerateAndSaveSuitTemplate : RequestHandler<GenerateAndSaveSuitTemplate.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAndSaveSuitTemplate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Generate(TemplateData templateData, DocumentType documentType, [CanBeNull] Case @case, IXpertdocTemplateData templateDataData)
        {
            var documentTypes = documentType.GetIncludedDocumentTypes();
            foreach (var includedDocumentType in documentTypes)
            {
                var filePath = GetFile(templateData, includedDocumentType, @case);
                var notification = QueueTemplateGeneration(templateDataData, includedDocumentType, filePath, templateData.CreatedBy);
                if (!notification.IsValid)
                {
                    return notification;
                }
            }

            return Notification.Empty;
        }

        public string GetFile(TemplateData templateData, DocumentType documentType, [CanBeNull] Case @case)
        {
            var userDirectoryPath = GetUserDirectoryPath(templateData);

            var caseNumber = @case?.CauseNumber ?? @case?.ControlNumber ?? templateData?.CauseListControlNumber;
            var uniqueKey = string.IsNullOrEmpty(caseNumber) ? "" : $"{caseNumber} - ";
            var defendantStyling = string.IsNullOrEmpty(@case?.DefendantStyling) ? "" : $"{@case.DefendantStyling.TrimIfLongerThan(20)} - ";
            var fileName = $"{uniqueKey}{defendantStyling}{documentType.FileNameSuffix} - {_mediator.CurrentDateTime():yyyyMMdd.HHmmss}.docx";
            var sanitizedFileName = GetSanitizedFileName(fileName);
            return Path.Combine(userDirectoryPath, sanitizedFileName);
        }

        [NotNull]
        public static string GetSanitizedFileName(string fileName)
        {
            var invalidFileNameChars = Path.GetInvalidFileNameChars().ToList();
            return string.Join("", fileName.Split(invalidFileNameChars.ToArray()));
        }

        private string GetUserDirectoryPath(IHaveCreatedBy templateData)
        {
            return _mediator.Send(new GetUserLegalDocumentsDirectory.Request(templateData.CreatedBy?.LoginName)).Result;
        }

        private Notification QueueTemplateGeneration(IXpertdocTemplateData templateData, DocumentType documentType, string documentFilePath, User user)
        {
            var templateClassName = documentType.TemplateClassName;
            return _mediator.Send(new QueueTemplateGeneration.Request(templateData, templateClassName, documentType.Description, documentFilePath, user)).Result;
        }

        protected override Notification Handle(Request request)
        {
            return Generate(request.TemplateData, request.DocumentType, request.Case, request.TemplateDataData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(TemplateData templateData, DocumentType documentType, [CanBeNull] Case @case, IXpertdocTemplateData templateDataData)
            {
                TemplateData = templateData;
                DocumentType = documentType;
                Case = @case;
                TemplateDataData = templateDataData;
            }

            public TemplateData TemplateData { get; }
            public DocumentType DocumentType { get; }
            public Case Case { get; }
            public IXpertdocTemplateData TemplateDataData { get; }
        }
    }
}