using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteFormsBankFileAngular : RequestHandler<DeleteFormsBankFileAngular.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "File you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteFormsBankFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(RavenForm form)
        {
            var url = _mediator.Send(new GetFormBankFile.Request(form.Id, form.FileName)).Result;
            if (string.IsNullOrEmpty(url))
            {
                return Alert.Failure(FileNotExistsErrorMessage);
            }

            DeleteFile(form.FormId, url);
            form.FileName = null;
            return _mediator.SaveToRavenDb(form).ToAlert("File was successfully deleted");
        }

        private void DeleteFile(string id, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var uploadFormBankDocumentsDirectory = Core.Constants.FilePaths.UploadFormsBankDirectory;
                var directoryStructureForFile = _mediator.Send(new GetDirectoryStructureForFile.Request(id)).Result;
                var filePath = _mediator.Send(new GetStorageDirectory.Request(uploadFormBankDocumentsDirectory, directoryStructureForFile)).Result;
                filePath = Path.Combine(filePath, id, fileName);
                _mediator.Send(new DeleteFile.Request(filePath)).Wait();
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var form = _mediator.TryGetForm(request.Id);
            if (form is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenForm>(request.Id);
            }
            return Delete(form);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
        }
    }
}