using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetCommonDefendantFileById : RequestHandler<GetCommonDefendantFileById.Request, CommonDefendantFile>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonDefendantFileById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override CommonDefendantFile Handle(Request request)
        {
            return _repository
                .Get<CommonDefendantFile>(request.CommonDefendantFileId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonDefendantFile>
        {
            public Request(int commonDefendantFileId)
            {
                CommonDefendantFileId = commonDefendantFileId;
            }

            public int CommonDefendantFileId { get; }
        }
    }
}