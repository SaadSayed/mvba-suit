using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Uploads;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ListBankruptcyFiles : RequestHandler<ListBankruptcyFiles.Request, IList<FileDetail>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyFiles(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<FileDetail> List(BankruptcyCase bankruptcyCase)
        {
            var files = _mediator.Send(new GetUploadedFileDetails.Request(FileUploadCaseType.BankruptcyCase, bankruptcyCase.CreateDate, bankruptcyCase.Id.ToString(), bankruptcyCase.Id)).Result;

            return files;
        }

        protected override IList<FileDetail> Handle(Request request)
        {
            return List(request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<FileDetail>>
        {
            public Request(BankruptcyCase bankruptcyCase)
            {
                BankruptcyCase = bankruptcyCase;
            }

            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}