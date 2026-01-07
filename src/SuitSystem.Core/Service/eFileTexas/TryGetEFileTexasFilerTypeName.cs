using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasFilerTypeName : RequestHandler<TryGetEFileTexasFilerTypeName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasFilerTypeName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private string Get(string courtCode, string filerTypeCode)
        {
            var notification = _mediator.Send(new GetEFileTexasFilerTypeCodes.Request(courtCode)).Result;
            return notification.Item2.IsValid ? notification.Item1.FirstOrDefault(x => x.Code == filerTypeCode)?.Name : null;
        }

        protected override string Handle(Request request)
        {
            return Get(request.CourtCode, request.FilerTypeCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string courtCode, string filerTypeCode)
            {
                CourtCode = courtCode;
                FilerTypeCode = filerTypeCode;
            }

            public string CourtCode { get; }
            public string FilerTypeCode { get; }
        }
    }
}