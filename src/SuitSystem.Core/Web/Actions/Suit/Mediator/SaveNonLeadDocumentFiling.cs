using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class SaveNonLeadDocumentFiling : RequestHandler<SaveNonLeadDocumentFiling.Request, Alert>
    {
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IEFilingService _eFilingService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveNonLeadDocumentFiling(
            IMediator mediator,
            IEFileTexasFileSystemService eFileTexasFileSystemService,
            IEFilingService eFilingService)
        {
            _mediator = mediator;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
            _eFilingService = eFilingService;
        }

        private Alert UploadFile([NotNull] IHaveAttachmentFields model, [NotNull] IHttpPostedFileBaseWrapper file)
        {
            var @case = _mediator.GetSuitCase(model.CaseId);
            var alert = _eFilingService.ValidateUploadedFile(file, @case);
            if (alert.IsError())
            {
                return alert;
            }

            if (model.DocumentType.SelectedValue?.Key is null || string.IsNullOrEmpty(model.DocumentType.SelectedValue.Key))
            {
                return Alert.Failure("Please select a document type and try again.");
            }

            if (file.HavePostedFile && file.ContentLength > 0)
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var user = _mediator.CurrentUser();

                var eFileTexasDocumentFiling = _mediator.GetEFileTexasDocumentFiling(model.FilingId); // checked

                var eFileTexasDocument = new EFileTexasDocument
                {
                    EFileTexasDocumentType = EFileTexasDocumentType.GetFor(model.EFileTexasDocumentType).OrDefault(),
                    LegalDocument = _mediator.GetAllLegalDocuments()
                                        .FirstOrDefault(x => string.Equals(x.Name, "attachment", StringComparison.InvariantCultureIgnoreCase))
                                    ?? eFileTexasDocumentFiling.LeadDocument.LegalDocument,
                    FilingComponentCode = model.FilingComponentCode,
                    FileName = GenerateAndSaveSuitTemplate.GetSanitizedFileName(file.FileName),
                    CreateDate = currentDateTime,
                    CreatedBy = user,
                    Description = model.Description,
                    DocumentTypeCode = model.DocumentType.SelectedValue.Key
                };

                eFileTexasDocumentFiling.EFileTexasDocuments.Add(eFileTexasDocument);
                var saveDocumentAlert = _mediator.SaveToSqlServer(eFileTexasDocument);
                if (!saveDocumentAlert.IsSuccess())
                {
                    return Alert.Failure(saveDocumentAlert.Text);
                }

                var fileName = _eFileTexasFileSystemService.GetFileName(eFileTexasDocument);
                var path = Path.Combine(_eFileTexasFileSystemService.GetFilingDirectory(eFileTexasDocumentFiling, @case, EFilingService.BaseDirectoryKey), fileName);

                using (new AppPoolUserImpersonator())
                {
                    file.SaveAs(path);
                }

                var description = EFileTexasDocumentType.GetFor(model.EFileTexasDocumentType).Description;
                return Alert.Success($"Successfully added the {description} to the filing");
            }

            return Alert.Failure("Error uploading the file");
        }

        protected override Alert Handle(Request request)
        {
            return UploadFile(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] IHaveAttachmentFields model, [NotNull] IHttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            [NotNull]
            public IHaveAttachmentFields Model { get; }
            [NotNull]
            public IHttpPostedFileBaseWrapper File { get; }
        }
    }
}