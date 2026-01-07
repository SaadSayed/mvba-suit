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
    public sealed class GenerateAndSaveBankruptcyTemplate : RequestHandler<GenerateAndSaveBankruptcyTemplate.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAndSaveBankruptcyTemplate(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Generate(TemplateData templateData, SelectedData selectedData, BankruptcyCase bankruptcyCase, IXpertdocTemplateData templateDataData)
        {
            var filePath = GetFile(templateData, selectedData, bankruptcyCase);
            return QueueTemplateGeneration(templateDataData, selectedData.DocumentType, filePath, templateData.CreatedBy);
        }

        public string GetFile(IHaveCreatedBy templateData, SelectedData selectedData, BankruptcyCase bankruptcyCase)
        {
            var userDirectoryPath = GetUserDirectoryPath(templateData);
            var claimant = selectedData.Claimant is null ? "" : $"-{selectedData.Claimant.Jurisdiction.ContractSortName}";
            var fileName = $"{bankruptcyCase.CaseNumber.TrimIfLongerThan(20)}-{bankruptcyCase.Debtors.FirstOrDefault()?.Name.TrimIfLongerThan(20) ?? ""}{claimant}-{selectedData.DocumentType.FileNameSuffix} - {_mediator.CurrentDateTime():yyyyMMdd.HHmmss}.docx";
            var sanitizedFileName = string.Join("", fileName.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(userDirectoryPath, sanitizedFileName);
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
            return Generate(request.TemplateData, request.SelectedData, request.BankruptcyCase, request.TemplateDataData);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(TemplateData templateData, SelectedData selectedData, BankruptcyCase bankruptcyCase, IXpertdocTemplateData templateDataData)
            {
                TemplateData = templateData;
                SelectedData = selectedData;
                BankruptcyCase = bankruptcyCase;
                TemplateDataData = templateDataData;
            }

            public TemplateData TemplateData { get; }
            public SelectedData SelectedData { get; }
            public BankruptcyCase BankruptcyCase { get; }
            public IXpertdocTemplateData TemplateDataData { get; }
        }
    }
}