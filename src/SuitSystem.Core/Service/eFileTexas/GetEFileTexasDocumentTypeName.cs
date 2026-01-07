using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class GetEFileTexasDocumentTypeName : RequestHandler<GetEFileTexasDocumentTypeName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasDocumentTypeName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private string Get(string courtCode, string filingCode, string documentTypeCode)
        {
            var notification = _mediator.Send(new GetEFileTexasDocumentTypes.Request(courtCode, filingCode)).Result;
            return notification.Item2.IsValid
                ? notification.Item1.FirstOrDefault(x => x.Code == documentTypeCode)?.Name
                : null;
        }

        protected override string Handle(Request request)
        {
            return Get(request.CourtCode, request.FilingCode, request.DocumentTypeCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string courtCode, string filingCode, string documentTypeCode)
            {
                CourtCode = courtCode;
                FilingCode = filingCode;
                DocumentTypeCode = documentTypeCode;
            }

            public string CourtCode { get; }
            public string FilingCode { get; }
            public string DocumentTypeCode { get; }
        }
    }
}