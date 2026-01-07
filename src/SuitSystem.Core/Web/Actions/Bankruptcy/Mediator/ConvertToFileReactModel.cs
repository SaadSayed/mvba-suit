using System;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToFileReactModel : RequestHandler<ConvertToFileReactModel.Request, FileReactModel>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToFileReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private FileReactModel Convert(FileDetail fileDetail)
        {
            var types = FileUploadCaseType.BankruptcyCase.GetFileTypes(_mediator).ToDictionary(x => x.Description);
            if (!types.TryGetValue(fileDetail.fileType, out var fileType))
            {
                fileType = new KeyAndDescription("", "");
            }

            var createdBy = _mediator.Send(new TryGetUserByLoginNameResolveAlias.Request(fileDetail.createdBy)).Result; // createBy comes from last event log for this file so no updateBy
            return new FileReactModel
            {
                FileName = fileDetail.name,
                FileDescription = fileDetail.nameWithoutExtension,
                Key = ConvertFileNameToUrlSafeFileKey(fileDetail.url),
                LastUpdatedAt = fileDetail.createDateTime.ToIso8601String(),  // createDateTime comes from last event log for this file so no update date
                LastUpdatedBy = new KeyAndDescriptionReactModel(createdBy),
                FileType = new KeyAndDescriptionReactModel(fileType),
                IsStamped = fileDetail.stamped
            };
        }

        public static string ConvertFileNameToUrlSafeFileKey(string entityId, string fileIdentifier)
        {
            var fileKey = entityId + "|" + fileIdentifier;
            // 1. Convert the string to a byte array using UTF8 encoding.
            var bytes = Encoding.UTF8.GetBytes(fileKey);

            // 2. Perform standard Base64 encoding.
            var base64 = System.Convert.ToBase64String(bytes);

            // 3. Apply URL-safe substitutions and remove padding.
            var urlSafe = base64.Replace('+', '-').Replace('/', '_');

            // Remove trailing padding characters ('=').
            return urlSafe.TrimEnd('=');
        }

        public static string ConvertFileNameToUrlSafeFileKey(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }

            // we only use the case id and file hash because the other parts can be changed by the user after upload
            var fileParts = new StoredFileNameParts(fileName);
            return ConvertFileNameToUrlSafeFileKey(fileParts.CaseId, fileParts.FileHash);
        }

        public static Tuple<string,string> ConvertUrlSafeFileKeyToFileNameParts(string urlSafeFileKey)
        {
            if (string.IsNullOrEmpty(urlSafeFileKey))
            {
                return new Tuple<string, string>(null, null);
            }

            // 1. Reverse URL-safe substitutions.
            var base64 = urlSafeFileKey.Replace('-', '+').Replace('_', '/');

            // 2. Add Base64 padding back ('=').
            // Standard Base64 requires length to be a multiple of 4.
            var paddingNeeded = 4 - (base64.Length % 4);
            if (paddingNeeded > 0 && paddingNeeded < 4)
            {
                base64 = base64.PadRight(base64.Length + paddingNeeded, '=');
            }

            try
            {
                // 3. Perform standard Base64 decoding.
                var bytes = System.Convert.FromBase64String(base64);

                // 4. Convert the byte array back to a string using UTF8.
                var fileKey = Encoding.UTF8.GetString(bytes);
                var parts = fileKey.Split('|');
                return new Tuple<string, string>(parts[0], parts[1]);
            }
            catch (FormatException ex)
            {
                aeridyAndDevLogger.Error($"Error decoding string: {ex.Message}");
                return new Tuple<string, string>(null, null);
            }
        }

        protected override FileReactModel Handle(Request request)
        {
            return Convert(request.FileDetail);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<FileReactModel>
        {
            public Request([NotNull] FileDetail fileDetail)
            {
                FileDetail = fileDetail;
            }

            public FileDetail FileDetail { get; }
        }
    }
}