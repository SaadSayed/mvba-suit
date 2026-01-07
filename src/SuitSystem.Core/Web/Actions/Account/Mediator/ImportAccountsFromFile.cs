using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ImportAccountsFromFile : RequestHandler<ImportAccountsFromFile.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ImportAccountsFromFile(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Alert Save(ImportAccountsModel model, HttpPostedFileBaseWrapper file)
        {
            var fileDetail = new FileDetail();
            if (file?.HavePostedFile == true)
            {
                fileDetail.name = file.FileName;
                fileDetail.size = file.ContentLength;
                fileDetail.type = file.ContentType;
                if (file.FileName.IsNullOrEmpty(true))
                {
                    return Alert.Failure("Error uploading the file. Please select a file.");
                }
            }

            if (file?.ContentLength > 0)
            {
                var filePath = SaveFile(file, fileDetail);
                var inputModel = new ProcessImportAccountsModel
                {
                    JurisdictionKey = model.SelectedJurisdictionKey,
                    JurisdictionName = model.Jurisdiction?.SelectedValue?.Value,
                    BatchName = model.BatchName,
                    FileName = file.FileName
                };

                var user = _mediator.CurrentUser();

                if (!string.IsNullOrEmpty(model.BatchName))
                {
                    var batchModel = _mediator.Send(new CreateBatchAngular.Request
                    {
                        Name = model.BatchName
                    }).Result;

                    if (batchModel.Alert.IsError())
                    {
                        return batchModel.Alert;
                    }

                    inputModel.BatchId = batchModel.Id;
                }

                var message = new ProcessAccountsFromFileAsync.Request(inputModel, filePath);
                _ravenDbMessageRepository.Save(message, user.LoginName);

//				_mediator.Send(new ProcessAccountsFromFile.Request(model, filePath)).Wait();
            }
            else
            {
                return Alert.Failure("Error uploading the file.");
            }

            return Alert.Success("Successfully uploaded the file and you will be notified when the file has been processed");
        }

        private string SaveFile(HttpPostedFileBaseWrapper file, FileDetail fileDetail)
        {
            var fileName = fileDetail.name;
            var fileExtension = Path.GetExtension(fileName) ?? "";
            var fileWithoutExtension = Path.GetFileNameWithoutExtension(fileName) ?? "";
            fileWithoutExtension = fileWithoutExtension.Replace(".", " ");
            if (fileWithoutExtension.Length > StoredFileNameParts.MaxFileNameLength)
            {
                // try to keep the file name + directory path from exceeding Windows maximum of 255 chars
                var maxLength = fileWithoutExtension.Length - StoredFileNameParts.MaxFileNameLength;
                fileWithoutExtension = fileWithoutExtension.Substring(0, Math.Max(1, maxLength));
            }

            fileName = $"{fileWithoutExtension}{fileExtension}";

            return SaveFile(file, fileName);
        }

        private string SaveFile(HttpPostedFileBaseWrapper file, string fileName)
        {
            using (new AppPoolUserImpersonator())
            {
                var filePath = _mediator.GetApplicationConfigurationSetting(Core.Constants.FilePaths.UploadImportAccountsPath);

                var path = Path.Combine(filePath, fileName);
                file.SaveAs(path);
                return path;
            }
        }
        
        protected override Alert Handle(Request request)
        {
            return Save(request.Model, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ImportAccountsModel model, HttpPostedFileBaseWrapper file)
            {
                Model = model;
                File = file;
            }

            public ImportAccountsModel Model { get; }
            public HttpPostedFileBaseWrapper File { get; }
        }
    }
}