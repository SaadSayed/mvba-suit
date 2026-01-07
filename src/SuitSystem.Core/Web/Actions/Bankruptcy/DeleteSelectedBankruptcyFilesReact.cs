using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Uploads;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteSelectedBankruptcyFilesReact : RequestHandler<DeleteSelectedBankruptcyFilesReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSelectedBankruptcyFilesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Get(string bankruptcyCaseId, ICollection<string> urlSafeKeys)
        {
            var bankruptcyCase = _mediator.GetBankruptcyCase(bankruptcyCaseId); // checked

            var filesBefore = _mediator.Send(new ListBankruptcyFiles.Request(bankruptcyCase)).Result;

            // Behavior could seem unexpected to the user if they somehow uploaded multiple files with the same hash
            // and it removes the wrong one. But we don't know which one they picked. Upload is supposed to prevent duplicates.
            var fileHashToFileName = filesBefore
                .GroupBy(x=>x.fileHash)
                .Select(x=>x.First())
                .ToDictionary(x=>x.fileHash, x=>x.url);
            var fileHashesToDelete = urlSafeKeys
                .Select(ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts)
                .Where(x=>x.Item1 == bankruptcyCaseId)
                .Select(x=>x.Item2)
                .ToList();
            var filesToDelete = fileHashesToDelete
                .Where(x => fileHashToFileName.ContainsKey(x))
                .Select<string,string>(x => fileHashToFileName[x])
                .ToList();

            var alert = _mediator.Send(new DeleteUploadedFileAngular.Request
            {
                EntityType = FileUploadCaseType.BankruptcyCase.Key,
                Files = filesToDelete,
                Id = bankruptcyCaseId
            }).Result;

            if (filesToDelete.Count == urlSafeKeys.Count)
            {
                return alert;
            }

            return Alert.Warning("Some files could not be deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Get(request.BankruptcyCaseId, request.Keys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, ValidationRequireNonEmpty, NotNull, ValidationFieldLabel("File")]
            // ReSharper disable once AssignNullToNotNullAttribute
            public IList<string> Keys { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseId { get; set; } = null;
        }
    }
}